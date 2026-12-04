// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/config
// 文件名称：viteDevPlugin.ts
// 创建时间：2026-05-26
// 创建人：Takt365(Cursor AI)
// 功能描述：Vite 开发服务器插件（代理请求日志 + 客户端日志落盘 frontend/logs）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import { dirname, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import type { IncomingMessage, ServerResponse } from 'node:http';
import type { Plugin, ViteDevServer } from 'vite';
import type { LogReportPayload } from '../types/logger.types.ts';
import {
  TAKT_CLIENT_LOG_INGEST_PATH,
  writeClientLogEntriesToFiles,
} from './viteLogFileWriter.ts';

/** 开发代理路径前缀（与 vite.config 代理段一致） */
const DEV_LOG_PATH_PREFIXES = ['/api', '/connect', '/hubs'] as const;

const pluginDir = dirname(fileURLToPath(import.meta.url));
/** 前端本地日志目录（与 backend WebApi/logs 同级概念） */
const FRONTEND_LOGS_DIR = resolve(pluginDir, '../../logs');

/** 进程级守卫是否已安装（避免 configureServer 热更重复挂载） */
let processProxyCrashGuardInstalled = false;

/**
 * 是否为开发代理 / WebSocket 半断开类错误（可安全吞掉，避免 Vite 进程退出）
 * @param err 未捕获异常
 * @returns 可吞掉则为 true
 */
function isBenignDevProxyCrashError(err: unknown): boolean {
  const code =
    err && typeof err === 'object' && 'code' in err && typeof (err as { code?: unknown }).code === 'string'
      ? (err as { code: string }).code
      : '';
  const message =
    err instanceof Error
      ? err.message
      : err && typeof err === 'object' && 'message' in err && typeof (err as { message?: unknown }).message === 'string'
        ? (err as { message: string }).message
        : String(err ?? '');
  const text = `${code} ${message}`;
  if (
    code === 'ECONNRESET'
    || code === 'EPIPE'
    || code === 'ECONNABORTED'
    || code === 'ETIMEDOUT'
    || code === 'ECONNREFUSED'
    || code === 'ERR_HTTP_HEADERS_SENT'
    || code === 'WS_ERR_INVALID_CLOSE_CODE'
  ) {
    return true;
  }
  return (
    text.includes('ECONNRESET')
    || text.includes('EPIPE')
    || text.includes('WebSocket')
    || text.includes('socket hang up')
    || text.includes('Cannot set headers after they are sent')
    || text.includes('ERR_HTTP_HEADERS_SENT')
  );
}

/**
 * 安装进程级兜底：代理 WS/TLS 未监听 error 时 Node 默认退出，导致必须重新 npm run dev
 */
function installDevProxyProcessCrashGuard(): void {
  if (processProxyCrashGuardInstalled) {
    return;
  }
  processProxyCrashGuardInstalled = true;

  process.on('uncaughtException', (err) => {
    if (isBenignDevProxyCrashError(err)) {
      const message = err instanceof Error ? err.message : String(err);
      // eslint-disable-next-line no-console -- 开发环境终端调试
      console.info(`[Vite Dev] 已吞掉代理/WebSocket 未处理异常，避免进程退出: ${message}`);
      return;
    }
    // eslint-disable-next-line no-console -- 非代理类致命错误仍打印并退出
    console.error('[Vite Dev] uncaughtException', err);
    process.exit(1);
  });

  process.on('unhandledRejection', (reason) => {
    if (isBenignDevProxyCrashError(reason)) {
      const message = reason instanceof Error ? reason.message : String(reason);
      // eslint-disable-next-line no-console -- 开发环境终端调试
      console.info(`[Vite Dev] 已吞掉代理/WebSocket 未处理 Promise 拒绝，避免进程退出: ${message}`);
      return;
    }
    // eslint-disable-next-line no-console -- 非代理类拒绝仍打印（不强制 exit，留给 Vite 默认行为）
    console.error('[Vite Dev] unhandledRejection', reason);
  });
}

/**
 * 读取 POST 请求体
 * @param {IncomingMessage} req 请求
 * @returns {Promise<string>} UTF-8 文本
 */
function readRequestBody(req: IncomingMessage): Promise<string> {
  return new Promise((resolveBody, reject) => {
    const chunks: Buffer[] = [];
    req.on('data', (chunk: Buffer) => {
      chunks.push(chunk);
    });
    req.on('end', () => {
      resolveBody(Buffer.concat(chunks).toString('utf8'));
    });
    req.on('error', reject);
  });
}

/**
 * 处理客户端日志落盘请求
 * @param {IncomingMessage} req 请求
 * @param {ServerResponse} res 响应
 */
async function handleClientLogIngest(req: IncomingMessage, res: ServerResponse): Promise<void> {
  try {
    const body = await readRequestBody(req);
    const payload = JSON.parse(body) as LogReportPayload;
    if (!Array.isArray(payload.entries)) {
      res.statusCode = 400;
      res.end('Bad Request');
      return;
    }
    writeClientLogEntriesToFiles(FRONTEND_LOGS_DIR, payload.entries);
    res.statusCode = 204;
    res.end();
  } catch {
    res.statusCode = 400;
    res.end('Bad Request');
  }
}

/**
 * 开发服务器 API / OAuth / SignalR 请求日志 + 客户端日志落盘（仅 serve）
 * @returns {Plugin} Vite 插件
 */
export function vitePluginLogger(): Plugin {
  return {
    name: 'takt-vite-dev-logger',
    apply: 'serve',
    configureServer(server: ViteDevServer) {
      installDevProxyProcessCrashGuard();

      server.middlewares.use((req, res, next) => {
        const url = req.url?.split('?')[0] ?? '';
        if (url === TAKT_CLIENT_LOG_INGEST_PATH && req.method === 'POST') {
          void handleClientLogIngest(req, res);
          return;
        }
        const fullUrl = req.url ?? '';
        const shouldLog = DEV_LOG_PATH_PREFIXES.some((prefix) => fullUrl.startsWith(prefix));
        if (shouldLog) {
          // eslint-disable-next-line no-console -- 开发环境终端调试
          console.info(`[Vite Dev] ${req.method ?? 'GET'} ${fullUrl}`);
        }
        next();
      });
    },
  };
}
