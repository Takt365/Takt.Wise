<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/inventory-provision/components -->
<!-- 文件名称：InventoryProvisionLineForm.vue -->
<!-- 功能描述：存货跌价准备计提单据主表子表 inventoryProvisionLine 独立 CRUD 弹窗表单；defineExpose validate/getValues/resetFields。由 generate-vue-header-line-from-api.cjs 生成，风格与主表 *Form 一致 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form inventory-provision-line-form flex flex-col min-h-0"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="inventory-provision-line-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/7)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('plantCode')"
                name="plantCode"
              >
                <TaktSelect
                  v-model:value="formState.plantCode"
                  api-url="TaktPlants/options"
                  :placeholder="pi.ph('plantCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('lineNumber')"
                name="lineNumber"
              >
                <a-input-number
                  v-model:value="formState.lineNumber"
                  :placeholder="pi.ph('lineNumber')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('itemType')"
                name="itemType"
              >
                <a-input
                  v-model:value="formState.itemType"
                  :placeholder="pi.ph('itemType')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('division')"
                name="division"
              >
                <a-input
                  v-model:value="formState.division"
                  :placeholder="pi.ph('division')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('category')"
                name="category"
              >
                <a-input
                  v-model:value="formState.category"
                  :placeholder="pi.ph('category')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('modelGroup')"
                name="modelGroup"
              >
                <a-input
                  v-model:value="formState.modelGroup"
                  :placeholder="pi.ph('modelGroup')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialCode')"
                name="materialCode"
              >
                <TaktSelect
                  v-model:value="formState.materialCode"
                  api-url="TaktMaterialPlants/options"
                  :placeholder="pi.ph('materialCode')"
                  :disabled="!!formData?.inventoryProvisionLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('modelCode')"
                name="modelCode"
              >
                <a-input
                  v-model:value="formState.modelCode"
                  :placeholder="pi.ph('modelCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.inventoryProvisionLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('valuation')"
                name="valuation"
              >
                <TaktSelect
                  v-model:value="formState.valuation"
                  dict-type="logistics_materials_valuation_class"
                  :placeholder="pi.ph('valuation')"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/7)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('unitCode')"
                name="unitCode"
              >
                <a-input
                  v-model:value="formState.unitCode"
                  :placeholder="pi.ph('unitCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.inventoryProvisionLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('stockQuantity')"
                name="stockQuantity"
              >
                <a-input-number
                  v-model:value="formState.stockQuantity"
                  :placeholder="pi.ph('stockQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('unitCost')"
                name="unitCost"
              >
                <a-input-number
                  v-model:value="formState.unitCost"
                  :placeholder="pi.ph('unitCost')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('extendedCost')"
                name="extendedCost"
              >
                <a-input-number
                  v-model:value="formState.extendedCost"
                  :placeholder="pi.ph('extendedCost')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sellablePrice')"
                name="sellablePrice"
              >
                <a-input-number
                  v-model:value="formState.sellablePrice"
                  :placeholder="pi.ph('sellablePrice')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('normalQty')"
                name="normalQty"
              >
                <a-input-number
                  v-model:value="formState.normalQty"
                  :placeholder="pi.ph('normalQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('bStockQty')"
                name="bStockQty"
              >
                <a-input-number
                  v-model:value="formState.bStockQty"
                  :placeholder="pi.ph('bStockQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('bReserveRatio')"
                name="bReserveRatio"
              >
                <a-input-number
                  v-model:value="formState.bReserveRatio"
                  :placeholder="pi.ph('bReserveRatio')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('cStockQty')"
                name="cStockQty"
              >
                <a-input-number
                  v-model:value="formState.cStockQty"
                  :placeholder="pi.ph('cStockQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('cReserveRatio')"
                name="cReserveRatio"
              >
                <a-input-number
                  v-model:value="formState.cReserveRatio"
                  :placeholder="pi.ph('cReserveRatio')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-2"
        :tab="t('common.page.form.tabs.basicinfo') + ' (3/7)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('agingReserve')"
                name="agingReserve"
              >
                <a-input-number
                  v-model:value="formState.agingReserve"
                  :placeholder="pi.ph('agingReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('nrvReserve')"
                name="nrvReserve"
              >
                <a-input-number
                  v-model:value="formState.nrvReserve"
                  :placeholder="pi.ph('nrvReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('finalReserve')"
                name="finalReserve"
              >
                <a-input-number
                  v-model:value="formState.finalReserve"
                  :placeholder="pi.ph('finalReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('adjustmentsReserve')"
                name="adjustmentsReserve"
              >
                <a-input-number
                  v-model:value="formState.adjustmentsReserve"
                  :placeholder="pi.ph('adjustmentsReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('bStockReserve')"
                name="bStockReserve"
              >
                <a-input-number
                  v-model:value="formState.bStockReserve"
                  :placeholder="pi.ph('bStockReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('cStockReserve')"
                name="cStockReserve"
              >
                <a-input-number
                  v-model:value="formState.cStockReserve"
                  :placeholder="pi.ph('cStockReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalReserve')"
                name="totalReserve"
              >
                <a-input-number
                  v-model:value="formState.totalReserve"
                  :placeholder="pi.ph('totalReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('currentReserve')"
                name="currentReserve"
              >
                <a-input-number
                  v-model:value="formState.currentReserve"
                  :placeholder="pi.ph('currentReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('addReserveRequired')"
                name="addReserveRequired"
              >
                <a-input-number
                  v-model:value="formState.addReserveRequired"
                  :placeholder="pi.ph('addReserveRequired')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aStockQty1Year')"
                name="aStockQty1Year"
              >
                <a-input-number
                  v-model:value="formState.aStockQty1Year"
                  :placeholder="pi.ph('aStockQty1Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-3"
        :tab="t('common.page.form.tabs.basicinfo') + ' (4/7)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aStockQty2Year')"
                name="aStockQty2Year"
              >
                <a-input-number
                  v-model:value="formState.aStockQty2Year"
                  :placeholder="pi.ph('aStockQty2Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aStockQty3Year')"
                name="aStockQty3Year"
              >
                <a-input-number
                  v-model:value="formState.aStockQty3Year"
                  :placeholder="pi.ph('aStockQty3Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aStockQty4Year')"
                name="aStockQty4Year"
              >
                <a-input-number
                  v-model:value="formState.aStockQty4Year"
                  :placeholder="pi.ph('aStockQty4Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aStockQty5Year')"
                name="aStockQty5Year"
              >
                <a-input-number
                  v-model:value="formState.aStockQty5Year"
                  :placeholder="pi.ph('aStockQty5Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aStockQty6Year')"
                name="aStockQty6Year"
              >
                <a-input-number
                  v-model:value="formState.aStockQty6Year"
                  :placeholder="pi.ph('aStockQty6Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aStockQty7Year')"
                name="aStockQty7Year"
              >
                <a-input-number
                  v-model:value="formState.aStockQty7Year"
                  :placeholder="pi.ph('aStockQty7Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aStockQty8Year')"
                name="aStockQty8Year"
              >
                <a-input-number
                  v-model:value="formState.aStockQty8Year"
                  :placeholder="pi.ph('aStockQty8Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aStockQty9Year')"
                name="aStockQty9Year"
              >
                <a-input-number
                  v-model:value="formState.aStockQty9Year"
                  :placeholder="pi.ph('aStockQty9Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aStockQty10Year')"
                name="aStockQty10Year"
              >
                <a-input-number
                  v-model:value="formState.aStockQty10Year"
                  :placeholder="pi.ph('aStockQty10Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('reserveAmount')"
                name="reserveAmount"
              >
                <a-input-number
                  v-model:value="formState.reserveAmount"
                  :placeholder="pi.ph('reserveAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-4"
        :tab="t('common.page.form.tabs.basicinfo') + ' (5/7)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aBalance1Year')"
                name="aBalance1Year"
              >
                <a-input-number
                  v-model:value="formState.aBalance1Year"
                  :placeholder="pi.ph('aBalance1Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aBalance2Year')"
                name="aBalance2Year"
              >
                <a-input-number
                  v-model:value="formState.aBalance2Year"
                  :placeholder="pi.ph('aBalance2Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aBalance3Year')"
                name="aBalance3Year"
              >
                <a-input-number
                  v-model:value="formState.aBalance3Year"
                  :placeholder="pi.ph('aBalance3Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aBalance4Year')"
                name="aBalance4Year"
              >
                <a-input-number
                  v-model:value="formState.aBalance4Year"
                  :placeholder="pi.ph('aBalance4Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aBalance5Year')"
                name="aBalance5Year"
              >
                <a-input-number
                  v-model:value="formState.aBalance5Year"
                  :placeholder="pi.ph('aBalance5Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aBalance6Year')"
                name="aBalance6Year"
              >
                <a-input-number
                  v-model:value="formState.aBalance6Year"
                  :placeholder="pi.ph('aBalance6Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aBalance7Year')"
                name="aBalance7Year"
              >
                <a-input-number
                  v-model:value="formState.aBalance7Year"
                  :placeholder="pi.ph('aBalance7Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aBalance8Year')"
                name="aBalance8Year"
              >
                <a-input-number
                  v-model:value="formState.aBalance8Year"
                  :placeholder="pi.ph('aBalance8Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aBalance9Year')"
                name="aBalance9Year"
              >
                <a-input-number
                  v-model:value="formState.aBalance9Year"
                  :placeholder="pi.ph('aBalance9Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('aBalance10Year')"
                name="aBalance10Year"
              >
                <a-input-number
                  v-model:value="formState.aBalance10Year"
                  :placeholder="pi.ph('aBalance10Year')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-5"
        :tab="t('common.page.form.tabs.basicinfo') + ' (6/7)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('bBalance')"
                name="bBalance"
              >
                <a-input-number
                  v-model:value="formState.bBalance"
                  :placeholder="pi.ph('bBalance')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('cBalance')"
                name="cBalance"
              >
                <a-input-number
                  v-model:value="formState.cBalance"
                  :placeholder="pi.ph('cBalance')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('isObsolete')"
                name="isObsolete"
              >
                <TaktSelect
                  v-model:value="formState.isObsolete"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isObsolete')"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-6"
        :tab="t('common.page.form.tabs.basicinfo') + ' (7/7)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('tenantCode')"
                name="tenantCode"
              >
                <a-input
                  v-model:value="formState.tenantCode"
                  :placeholder="pi.ph('tenantCode')"
                  show-count
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('companyCode')"
                name="companyCode"
              >
                <TaktSelect
                  v-model:value="formState.companyCode"
                  api-url="TaktCompanies/options"
                  :placeholder="pi.ph('companyCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('cultureCode')"
                name="cultureCode"
              >
                <TaktSelect
                  v-model:value="formState.cultureCode"
                  dict-type="sys_culture_code"
                  :placeholder="pi.ph('cultureCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item name="extField" class="takt-form-item-ext-field">
                <template #label>
                  <span class="takt-form-ext-field-label">
                    <a-tooltip :title="t('common.page.entity.extfieldhint')" placement="top">
                      <span class="takt-form-label-hint-icon"><RiQuestionLine class="takt-remix-icon" /></span>
                    </a-tooltip>
                    <span>{{ pi.label('extField') }}</span>
                  </span>
                </template>
                <a-textarea
                  v-model:value="formState.extField"
                  :placeholder="t('common.page.form.placeholder.extfield')"
                  :rows="4"
                  show-count
                  :maxlength="400"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('remark')" name="remark">
                <a-textarea
                  v-model:value="formState.remark"
                  :placeholder="pi.ph('remark')"
                  :rows="4"
                  show-count
                  :maxlength="500"
                  allow-clear
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
    </TaktFormTabs>
  </a-form>
</template>

<script setup lang="ts">
import { RiQuestionLine } from '@remixicon/vue'
/**
 * 存货跌价准备计提单据主表子表 inventoryProvisionLine 维护表单 · 由 generate-vue-header-line-from-api.cjs 生成
 * @module views/accounting/financial/inventory-provision/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useInventoryProvisionLineI18n } from '../composables/useInventoryProvisionLineI18n'

/** 实体字段 i18n */
const pi = useInventoryProvisionLineI18n()

import type { InventoryProvisionLineCreate } from '@/types/accounting/financial/inventoryProvisionLine.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'

/** i18n 翻译函数 */
const { t } = useI18n()

/** Pinia：租户上下文 */
const tenantStore = useTenantStore()
/** Pinia：用户上下文（当前公司 CultureCode 注入源） */
const userStore = useUserStore()

/**
 * 上下文隔离字段：租户 / 公司 / CultureCode / PlantCode（登录或公司切换注入；只读）
 * @param target 表单数据
 * @param force 为 true 时强制覆盖（新增态或上下文切换）
 */
function applyScopeDefaults(target: Record<string, unknown>, force = false) {
  if (force || !target.tenantCode) {
    target.tenantCode = tenantStore.tenantCode
  }
  if (force || !target.companyCode) {
    target.companyCode = tenantStore.companyCode
  }
  if (force || !target.cultureCode) {
    target.cultureCode = userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? ''
  }
  if (force || !target.plantCode) {
    const nextPlant = tenantStore.currentCompanyRelatedPlant || ''
    if (nextPlant) {
      target.plantCode = nextPlant
    }
  }
}
/** 表单内容区高度 class（字段多时 tab-10 行） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["plantCode","lineNumber","itemType","division","category","modelGroup","materialCode","modelCode","valuation","unitCode","stockQuantity","unitCost","extendedCost","sellablePrice","normalQty","bStockQty","bReserveRatio","cStockQty","cReserveRatio","agingReserve","nrvReserve","finalReserve","adjustmentsReserve","bStockReserve","cStockReserve","totalReserve","currentReserve","addReserveRequired","aStockQty1Year","aStockQty2Year","aStockQty3Year","aStockQty4Year","aStockQty5Year","aStockQty6Year","aStockQty7Year","aStockQty8Year","aStockQty9Year","aStockQty10Year","reserveAmount","aBalance1Year","aBalance2Year","aBalance3Year","aBalance4Year","aBalance5Year","aBalance6Year","aBalance7Year","aBalance8Year","aBalance9Year","aBalance10Year","bBalance","cBalance","isObsolete","tenantCode","companyCode","cultureCode","extField","remark"]



/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<InventoryProvisionLineCreate & { inventoryProvisionLineId?: string }> | null
  /** 父级提交 loading，禁用表单项 */
  loading?: boolean
  /** 主表选中行 Id（Create/Update 提交时写入外键） */
  masterId?: string
  /** 主表选中行快照（冗余 {主表}Code/Name、plantCode 等，供 Stamp 前前端回填） */
  masterRow?: Record<string, unknown> | null
}

const props = withDefaults(defineProps<Props>(), {
  formData: null,
  loading: false,
  masterId: '',
  masterRow: null,
})

/** a-form 实例 ref */
const formRef = ref()
/** 表单双向绑定模型 */
const formState = reactive<Record<string, unknown>>({})
/** 表单字段默认值（无字典默认项） */
function applyFormDefaults(target: Record<string, unknown>) {
  if (!target.tenantCode) target.tenantCode = tenantStore.tenantCode
  if (!target.companyCode) target.companyCode = tenantStore.companyCode
  if (!target.cultureCode) target.cultureCode = userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? ''
  if (!target.plantCode) {
    const nextPlant = tenantStore.currentCompanyRelatedPlant || ''
    if (nextPlant) target.plantCode = nextPlant
  }
  if (!target.relatedPlant) {
    const nextPlant = tenantStore.currentCompanyRelatedPlant || ''
    if (nextPlant) target.relatedPlant = nextPlant
  }
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载时预加载全量字典 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
})



/** 编辑态灌入 formData；新增态恢复默认值（须含 inventoryProvisionLineId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.inventoryProvisionLineId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])

      Object.assign(formState, next)
      formRef.value?.clearValidate()
    } else {
      Object.keys(formState).forEach((k) => delete formState[k])
      if (val && typeof val === 'object' && Object.keys(val).length > 0) {
        Object.assign(formState, val)
      }
      applyFormDefaults(formState)
      applyScopeDefaults(formState, true)
      formRef.value?.clearValidate()
    }
  },
  { immediate: true }
)

/** 公司/租户切换时，新增态表单同步隔离字段 */
watch(
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, tenantStore.currentCompanyRelatedPlant] as const,
  () => {
    if (!props.formData?.inventoryProvisionLineId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  lineNumber: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('lineNumber'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('lineNumber'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  materialCode: [
    {
      required: true,
      message: pi.ph('materialCode'),
      trigger: 'change'
    }
  ],
  valuation: [
    {
      required: true,
      message: pi.ph('valuation'),
      trigger: 'change'
    }
  ],
  stockQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('stockQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('stockQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  unitCost: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('unitCost'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('unitCost'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  extendedCost: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('extendedCost'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('extendedCost'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  sellablePrice: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('sellablePrice'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('sellablePrice'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  normalQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('normalQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('normalQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  bStockQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('bStockQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('bStockQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  bReserveRatio: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('bReserveRatio'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('bReserveRatio'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  cStockQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('cStockQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('cStockQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  cReserveRatio: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('cReserveRatio'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('cReserveRatio'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  agingReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('agingReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('agingReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  nrvReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('nrvReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('nrvReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  finalReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('finalReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('finalReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  adjustmentsReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('adjustmentsReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('adjustmentsReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  bStockReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('bStockReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('bStockReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  cStockReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('cStockReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('cStockReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  currentReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('currentReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('currentReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  addReserveRequired: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('addReserveRequired'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('addReserveRequired'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aStockQty1Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aStockQty1Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aStockQty1Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aStockQty2Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aStockQty2Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aStockQty2Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aStockQty3Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aStockQty3Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aStockQty3Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aStockQty4Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aStockQty4Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aStockQty4Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aStockQty5Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aStockQty5Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aStockQty5Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aStockQty6Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aStockQty6Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aStockQty6Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aStockQty7Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aStockQty7Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aStockQty7Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aStockQty8Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aStockQty8Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aStockQty8Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aStockQty9Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aStockQty9Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aStockQty9Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aStockQty10Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aStockQty10Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aStockQty10Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  reserveAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('reserveAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('reserveAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aBalance1Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aBalance1Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aBalance1Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aBalance2Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aBalance2Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aBalance2Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aBalance3Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aBalance3Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aBalance3Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aBalance4Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aBalance4Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aBalance4Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aBalance5Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aBalance5Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aBalance5Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aBalance6Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aBalance6Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aBalance6Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aBalance7Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aBalance7Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aBalance7Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aBalance8Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aBalance8Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aBalance8Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aBalance9Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aBalance9Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aBalance9Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  aBalance10Year: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('aBalance10Year'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('aBalance10Year'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  bBalance: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('bBalance'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('bBalance'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  cBalance: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('cBalance'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('cBalance'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  isObsolete: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isObsolete'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isObsolete'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  return formState
}

/** 映射为 Create/Update DTO（含主表外键 inventoryProvisionHeaderId） */
function getValues(): Record<string, unknown> {
  const payload = { ...formState }
  if ('lineNumber' in payload) {
    const rawlineNumber = payload.lineNumber
    if (rawlineNumber === undefined || rawlineNumber === null || rawlineNumber === '') {
      delete payload.lineNumber
    } else {
      const numlineNumber = typeof rawlineNumber === 'number' ? rawlineNumber : Number(rawlineNumber)
      if (Number.isFinite(numlineNumber)) payload.lineNumber = numlineNumber
      else delete payload.lineNumber
    }
  }
  if ('stockQuantity' in payload) {
    const rawstockQuantity = payload.stockQuantity
    if (rawstockQuantity === undefined || rawstockQuantity === null || rawstockQuantity === '') {
      delete payload.stockQuantity
    } else {
      const numstockQuantity = typeof rawstockQuantity === 'number' ? rawstockQuantity : Number(rawstockQuantity)
      if (Number.isFinite(numstockQuantity)) payload.stockQuantity = numstockQuantity
      else delete payload.stockQuantity
    }
  }
  if ('unitCost' in payload) {
    const rawunitCost = payload.unitCost
    if (rawunitCost === undefined || rawunitCost === null || rawunitCost === '') {
      delete payload.unitCost
    } else {
      const numunitCost = typeof rawunitCost === 'number' ? rawunitCost : Number(rawunitCost)
      if (Number.isFinite(numunitCost)) payload.unitCost = numunitCost
      else delete payload.unitCost
    }
  }
  if ('extendedCost' in payload) {
    const rawextendedCost = payload.extendedCost
    if (rawextendedCost === undefined || rawextendedCost === null || rawextendedCost === '') {
      delete payload.extendedCost
    } else {
      const numextendedCost = typeof rawextendedCost === 'number' ? rawextendedCost : Number(rawextendedCost)
      if (Number.isFinite(numextendedCost)) payload.extendedCost = numextendedCost
      else delete payload.extendedCost
    }
  }
  if ('sellablePrice' in payload) {
    const rawsellablePrice = payload.sellablePrice
    if (rawsellablePrice === undefined || rawsellablePrice === null || rawsellablePrice === '') {
      delete payload.sellablePrice
    } else {
      const numsellablePrice = typeof rawsellablePrice === 'number' ? rawsellablePrice : Number(rawsellablePrice)
      if (Number.isFinite(numsellablePrice)) payload.sellablePrice = numsellablePrice
      else delete payload.sellablePrice
    }
  }
  if ('normalQty' in payload) {
    const rawnormalQty = payload.normalQty
    if (rawnormalQty === undefined || rawnormalQty === null || rawnormalQty === '') {
      delete payload.normalQty
    } else {
      const numnormalQty = typeof rawnormalQty === 'number' ? rawnormalQty : Number(rawnormalQty)
      if (Number.isFinite(numnormalQty)) payload.normalQty = numnormalQty
      else delete payload.normalQty
    }
  }
  if ('bStockQty' in payload) {
    const rawbStockQty = payload.bStockQty
    if (rawbStockQty === undefined || rawbStockQty === null || rawbStockQty === '') {
      delete payload.bStockQty
    } else {
      const numbStockQty = typeof rawbStockQty === 'number' ? rawbStockQty : Number(rawbStockQty)
      if (Number.isFinite(numbStockQty)) payload.bStockQty = numbStockQty
      else delete payload.bStockQty
    }
  }
  if ('bReserveRatio' in payload) {
    const rawbReserveRatio = payload.bReserveRatio
    if (rawbReserveRatio === undefined || rawbReserveRatio === null || rawbReserveRatio === '') {
      delete payload.bReserveRatio
    } else {
      const numbReserveRatio = typeof rawbReserveRatio === 'number' ? rawbReserveRatio : Number(rawbReserveRatio)
      if (Number.isFinite(numbReserveRatio)) payload.bReserveRatio = numbReserveRatio
      else delete payload.bReserveRatio
    }
  }
  if ('cStockQty' in payload) {
    const rawcStockQty = payload.cStockQty
    if (rawcStockQty === undefined || rawcStockQty === null || rawcStockQty === '') {
      delete payload.cStockQty
    } else {
      const numcStockQty = typeof rawcStockQty === 'number' ? rawcStockQty : Number(rawcStockQty)
      if (Number.isFinite(numcStockQty)) payload.cStockQty = numcStockQty
      else delete payload.cStockQty
    }
  }
  if ('cReserveRatio' in payload) {
    const rawcReserveRatio = payload.cReserveRatio
    if (rawcReserveRatio === undefined || rawcReserveRatio === null || rawcReserveRatio === '') {
      delete payload.cReserveRatio
    } else {
      const numcReserveRatio = typeof rawcReserveRatio === 'number' ? rawcReserveRatio : Number(rawcReserveRatio)
      if (Number.isFinite(numcReserveRatio)) payload.cReserveRatio = numcReserveRatio
      else delete payload.cReserveRatio
    }
  }
  if ('agingReserve' in payload) {
    const rawagingReserve = payload.agingReserve
    if (rawagingReserve === undefined || rawagingReserve === null || rawagingReserve === '') {
      delete payload.agingReserve
    } else {
      const numagingReserve = typeof rawagingReserve === 'number' ? rawagingReserve : Number(rawagingReserve)
      if (Number.isFinite(numagingReserve)) payload.agingReserve = numagingReserve
      else delete payload.agingReserve
    }
  }
  if ('nrvReserve' in payload) {
    const rawnrvReserve = payload.nrvReserve
    if (rawnrvReserve === undefined || rawnrvReserve === null || rawnrvReserve === '') {
      delete payload.nrvReserve
    } else {
      const numnrvReserve = typeof rawnrvReserve === 'number' ? rawnrvReserve : Number(rawnrvReserve)
      if (Number.isFinite(numnrvReserve)) payload.nrvReserve = numnrvReserve
      else delete payload.nrvReserve
    }
  }
  if ('finalReserve' in payload) {
    const rawfinalReserve = payload.finalReserve
    if (rawfinalReserve === undefined || rawfinalReserve === null || rawfinalReserve === '') {
      delete payload.finalReserve
    } else {
      const numfinalReserve = typeof rawfinalReserve === 'number' ? rawfinalReserve : Number(rawfinalReserve)
      if (Number.isFinite(numfinalReserve)) payload.finalReserve = numfinalReserve
      else delete payload.finalReserve
    }
  }
  if ('adjustmentsReserve' in payload) {
    const rawadjustmentsReserve = payload.adjustmentsReserve
    if (rawadjustmentsReserve === undefined || rawadjustmentsReserve === null || rawadjustmentsReserve === '') {
      delete payload.adjustmentsReserve
    } else {
      const numadjustmentsReserve = typeof rawadjustmentsReserve === 'number' ? rawadjustmentsReserve : Number(rawadjustmentsReserve)
      if (Number.isFinite(numadjustmentsReserve)) payload.adjustmentsReserve = numadjustmentsReserve
      else delete payload.adjustmentsReserve
    }
  }
  if ('bStockReserve' in payload) {
    const rawbStockReserve = payload.bStockReserve
    if (rawbStockReserve === undefined || rawbStockReserve === null || rawbStockReserve === '') {
      delete payload.bStockReserve
    } else {
      const numbStockReserve = typeof rawbStockReserve === 'number' ? rawbStockReserve : Number(rawbStockReserve)
      if (Number.isFinite(numbStockReserve)) payload.bStockReserve = numbStockReserve
      else delete payload.bStockReserve
    }
  }
  if ('cStockReserve' in payload) {
    const rawcStockReserve = payload.cStockReserve
    if (rawcStockReserve === undefined || rawcStockReserve === null || rawcStockReserve === '') {
      delete payload.cStockReserve
    } else {
      const numcStockReserve = typeof rawcStockReserve === 'number' ? rawcStockReserve : Number(rawcStockReserve)
      if (Number.isFinite(numcStockReserve)) payload.cStockReserve = numcStockReserve
      else delete payload.cStockReserve
    }
  }
  if ('totalReserve' in payload) {
    const rawtotalReserve = payload.totalReserve
    if (rawtotalReserve === undefined || rawtotalReserve === null || rawtotalReserve === '') {
      delete payload.totalReserve
    } else {
      const numtotalReserve = typeof rawtotalReserve === 'number' ? rawtotalReserve : Number(rawtotalReserve)
      if (Number.isFinite(numtotalReserve)) payload.totalReserve = numtotalReserve
      else delete payload.totalReserve
    }
  }
  if ('currentReserve' in payload) {
    const rawcurrentReserve = payload.currentReserve
    if (rawcurrentReserve === undefined || rawcurrentReserve === null || rawcurrentReserve === '') {
      delete payload.currentReserve
    } else {
      const numcurrentReserve = typeof rawcurrentReserve === 'number' ? rawcurrentReserve : Number(rawcurrentReserve)
      if (Number.isFinite(numcurrentReserve)) payload.currentReserve = numcurrentReserve
      else delete payload.currentReserve
    }
  }
  if ('addReserveRequired' in payload) {
    const rawaddReserveRequired = payload.addReserveRequired
    if (rawaddReserveRequired === undefined || rawaddReserveRequired === null || rawaddReserveRequired === '') {
      delete payload.addReserveRequired
    } else {
      const numaddReserveRequired = typeof rawaddReserveRequired === 'number' ? rawaddReserveRequired : Number(rawaddReserveRequired)
      if (Number.isFinite(numaddReserveRequired)) payload.addReserveRequired = numaddReserveRequired
      else delete payload.addReserveRequired
    }
  }
  if ('aStockQty1Year' in payload) {
    const rawaStockQty1Year = payload.aStockQty1Year
    if (rawaStockQty1Year === undefined || rawaStockQty1Year === null || rawaStockQty1Year === '') {
      delete payload.aStockQty1Year
    } else {
      const numaStockQty1Year = typeof rawaStockQty1Year === 'number' ? rawaStockQty1Year : Number(rawaStockQty1Year)
      if (Number.isFinite(numaStockQty1Year)) payload.aStockQty1Year = numaStockQty1Year
      else delete payload.aStockQty1Year
    }
  }
  if ('aStockQty2Year' in payload) {
    const rawaStockQty2Year = payload.aStockQty2Year
    if (rawaStockQty2Year === undefined || rawaStockQty2Year === null || rawaStockQty2Year === '') {
      delete payload.aStockQty2Year
    } else {
      const numaStockQty2Year = typeof rawaStockQty2Year === 'number' ? rawaStockQty2Year : Number(rawaStockQty2Year)
      if (Number.isFinite(numaStockQty2Year)) payload.aStockQty2Year = numaStockQty2Year
      else delete payload.aStockQty2Year
    }
  }
  if ('aStockQty3Year' in payload) {
    const rawaStockQty3Year = payload.aStockQty3Year
    if (rawaStockQty3Year === undefined || rawaStockQty3Year === null || rawaStockQty3Year === '') {
      delete payload.aStockQty3Year
    } else {
      const numaStockQty3Year = typeof rawaStockQty3Year === 'number' ? rawaStockQty3Year : Number(rawaStockQty3Year)
      if (Number.isFinite(numaStockQty3Year)) payload.aStockQty3Year = numaStockQty3Year
      else delete payload.aStockQty3Year
    }
  }
  if ('aStockQty4Year' in payload) {
    const rawaStockQty4Year = payload.aStockQty4Year
    if (rawaStockQty4Year === undefined || rawaStockQty4Year === null || rawaStockQty4Year === '') {
      delete payload.aStockQty4Year
    } else {
      const numaStockQty4Year = typeof rawaStockQty4Year === 'number' ? rawaStockQty4Year : Number(rawaStockQty4Year)
      if (Number.isFinite(numaStockQty4Year)) payload.aStockQty4Year = numaStockQty4Year
      else delete payload.aStockQty4Year
    }
  }
  if ('aStockQty5Year' in payload) {
    const rawaStockQty5Year = payload.aStockQty5Year
    if (rawaStockQty5Year === undefined || rawaStockQty5Year === null || rawaStockQty5Year === '') {
      delete payload.aStockQty5Year
    } else {
      const numaStockQty5Year = typeof rawaStockQty5Year === 'number' ? rawaStockQty5Year : Number(rawaStockQty5Year)
      if (Number.isFinite(numaStockQty5Year)) payload.aStockQty5Year = numaStockQty5Year
      else delete payload.aStockQty5Year
    }
  }
  if ('aStockQty6Year' in payload) {
    const rawaStockQty6Year = payload.aStockQty6Year
    if (rawaStockQty6Year === undefined || rawaStockQty6Year === null || rawaStockQty6Year === '') {
      delete payload.aStockQty6Year
    } else {
      const numaStockQty6Year = typeof rawaStockQty6Year === 'number' ? rawaStockQty6Year : Number(rawaStockQty6Year)
      if (Number.isFinite(numaStockQty6Year)) payload.aStockQty6Year = numaStockQty6Year
      else delete payload.aStockQty6Year
    }
  }
  if ('aStockQty7Year' in payload) {
    const rawaStockQty7Year = payload.aStockQty7Year
    if (rawaStockQty7Year === undefined || rawaStockQty7Year === null || rawaStockQty7Year === '') {
      delete payload.aStockQty7Year
    } else {
      const numaStockQty7Year = typeof rawaStockQty7Year === 'number' ? rawaStockQty7Year : Number(rawaStockQty7Year)
      if (Number.isFinite(numaStockQty7Year)) payload.aStockQty7Year = numaStockQty7Year
      else delete payload.aStockQty7Year
    }
  }
  if ('aStockQty8Year' in payload) {
    const rawaStockQty8Year = payload.aStockQty8Year
    if (rawaStockQty8Year === undefined || rawaStockQty8Year === null || rawaStockQty8Year === '') {
      delete payload.aStockQty8Year
    } else {
      const numaStockQty8Year = typeof rawaStockQty8Year === 'number' ? rawaStockQty8Year : Number(rawaStockQty8Year)
      if (Number.isFinite(numaStockQty8Year)) payload.aStockQty8Year = numaStockQty8Year
      else delete payload.aStockQty8Year
    }
  }
  if ('aStockQty9Year' in payload) {
    const rawaStockQty9Year = payload.aStockQty9Year
    if (rawaStockQty9Year === undefined || rawaStockQty9Year === null || rawaStockQty9Year === '') {
      delete payload.aStockQty9Year
    } else {
      const numaStockQty9Year = typeof rawaStockQty9Year === 'number' ? rawaStockQty9Year : Number(rawaStockQty9Year)
      if (Number.isFinite(numaStockQty9Year)) payload.aStockQty9Year = numaStockQty9Year
      else delete payload.aStockQty9Year
    }
  }
  if ('aStockQty10Year' in payload) {
    const rawaStockQty10Year = payload.aStockQty10Year
    if (rawaStockQty10Year === undefined || rawaStockQty10Year === null || rawaStockQty10Year === '') {
      delete payload.aStockQty10Year
    } else {
      const numaStockQty10Year = typeof rawaStockQty10Year === 'number' ? rawaStockQty10Year : Number(rawaStockQty10Year)
      if (Number.isFinite(numaStockQty10Year)) payload.aStockQty10Year = numaStockQty10Year
      else delete payload.aStockQty10Year
    }
  }
  if ('reserveAmount' in payload) {
    const rawreserveAmount = payload.reserveAmount
    if (rawreserveAmount === undefined || rawreserveAmount === null || rawreserveAmount === '') {
      delete payload.reserveAmount
    } else {
      const numreserveAmount = typeof rawreserveAmount === 'number' ? rawreserveAmount : Number(rawreserveAmount)
      if (Number.isFinite(numreserveAmount)) payload.reserveAmount = numreserveAmount
      else delete payload.reserveAmount
    }
  }
  if ('aBalance1Year' in payload) {
    const rawaBalance1Year = payload.aBalance1Year
    if (rawaBalance1Year === undefined || rawaBalance1Year === null || rawaBalance1Year === '') {
      delete payload.aBalance1Year
    } else {
      const numaBalance1Year = typeof rawaBalance1Year === 'number' ? rawaBalance1Year : Number(rawaBalance1Year)
      if (Number.isFinite(numaBalance1Year)) payload.aBalance1Year = numaBalance1Year
      else delete payload.aBalance1Year
    }
  }
  if ('aBalance2Year' in payload) {
    const rawaBalance2Year = payload.aBalance2Year
    if (rawaBalance2Year === undefined || rawaBalance2Year === null || rawaBalance2Year === '') {
      delete payload.aBalance2Year
    } else {
      const numaBalance2Year = typeof rawaBalance2Year === 'number' ? rawaBalance2Year : Number(rawaBalance2Year)
      if (Number.isFinite(numaBalance2Year)) payload.aBalance2Year = numaBalance2Year
      else delete payload.aBalance2Year
    }
  }
  if ('aBalance3Year' in payload) {
    const rawaBalance3Year = payload.aBalance3Year
    if (rawaBalance3Year === undefined || rawaBalance3Year === null || rawaBalance3Year === '') {
      delete payload.aBalance3Year
    } else {
      const numaBalance3Year = typeof rawaBalance3Year === 'number' ? rawaBalance3Year : Number(rawaBalance3Year)
      if (Number.isFinite(numaBalance3Year)) payload.aBalance3Year = numaBalance3Year
      else delete payload.aBalance3Year
    }
  }
  if ('aBalance4Year' in payload) {
    const rawaBalance4Year = payload.aBalance4Year
    if (rawaBalance4Year === undefined || rawaBalance4Year === null || rawaBalance4Year === '') {
      delete payload.aBalance4Year
    } else {
      const numaBalance4Year = typeof rawaBalance4Year === 'number' ? rawaBalance4Year : Number(rawaBalance4Year)
      if (Number.isFinite(numaBalance4Year)) payload.aBalance4Year = numaBalance4Year
      else delete payload.aBalance4Year
    }
  }
  if ('aBalance5Year' in payload) {
    const rawaBalance5Year = payload.aBalance5Year
    if (rawaBalance5Year === undefined || rawaBalance5Year === null || rawaBalance5Year === '') {
      delete payload.aBalance5Year
    } else {
      const numaBalance5Year = typeof rawaBalance5Year === 'number' ? rawaBalance5Year : Number(rawaBalance5Year)
      if (Number.isFinite(numaBalance5Year)) payload.aBalance5Year = numaBalance5Year
      else delete payload.aBalance5Year
    }
  }
  if ('aBalance6Year' in payload) {
    const rawaBalance6Year = payload.aBalance6Year
    if (rawaBalance6Year === undefined || rawaBalance6Year === null || rawaBalance6Year === '') {
      delete payload.aBalance6Year
    } else {
      const numaBalance6Year = typeof rawaBalance6Year === 'number' ? rawaBalance6Year : Number(rawaBalance6Year)
      if (Number.isFinite(numaBalance6Year)) payload.aBalance6Year = numaBalance6Year
      else delete payload.aBalance6Year
    }
  }
  if ('aBalance7Year' in payload) {
    const rawaBalance7Year = payload.aBalance7Year
    if (rawaBalance7Year === undefined || rawaBalance7Year === null || rawaBalance7Year === '') {
      delete payload.aBalance7Year
    } else {
      const numaBalance7Year = typeof rawaBalance7Year === 'number' ? rawaBalance7Year : Number(rawaBalance7Year)
      if (Number.isFinite(numaBalance7Year)) payload.aBalance7Year = numaBalance7Year
      else delete payload.aBalance7Year
    }
  }
  if ('aBalance8Year' in payload) {
    const rawaBalance8Year = payload.aBalance8Year
    if (rawaBalance8Year === undefined || rawaBalance8Year === null || rawaBalance8Year === '') {
      delete payload.aBalance8Year
    } else {
      const numaBalance8Year = typeof rawaBalance8Year === 'number' ? rawaBalance8Year : Number(rawaBalance8Year)
      if (Number.isFinite(numaBalance8Year)) payload.aBalance8Year = numaBalance8Year
      else delete payload.aBalance8Year
    }
  }
  if ('aBalance9Year' in payload) {
    const rawaBalance9Year = payload.aBalance9Year
    if (rawaBalance9Year === undefined || rawaBalance9Year === null || rawaBalance9Year === '') {
      delete payload.aBalance9Year
    } else {
      const numaBalance9Year = typeof rawaBalance9Year === 'number' ? rawaBalance9Year : Number(rawaBalance9Year)
      if (Number.isFinite(numaBalance9Year)) payload.aBalance9Year = numaBalance9Year
      else delete payload.aBalance9Year
    }
  }
  if ('aBalance10Year' in payload) {
    const rawaBalance10Year = payload.aBalance10Year
    if (rawaBalance10Year === undefined || rawaBalance10Year === null || rawaBalance10Year === '') {
      delete payload.aBalance10Year
    } else {
      const numaBalance10Year = typeof rawaBalance10Year === 'number' ? rawaBalance10Year : Number(rawaBalance10Year)
      if (Number.isFinite(numaBalance10Year)) payload.aBalance10Year = numaBalance10Year
      else delete payload.aBalance10Year
    }
  }
  if ('bBalance' in payload) {
    const rawbBalance = payload.bBalance
    if (rawbBalance === undefined || rawbBalance === null || rawbBalance === '') {
      delete payload.bBalance
    } else {
      const numbBalance = typeof rawbBalance === 'number' ? rawbBalance : Number(rawbBalance)
      if (Number.isFinite(numbBalance)) payload.bBalance = numbBalance
      else delete payload.bBalance
    }
  }
  if ('cBalance' in payload) {
    const rawcBalance = payload.cBalance
    if (rawcBalance === undefined || rawcBalance === null || rawcBalance === '') {
      delete payload.cBalance
    } else {
      const numcBalance = typeof rawcBalance === 'number' ? rawcBalance : Number(rawcBalance)
      if (Number.isFinite(numcBalance)) payload.cBalance = numcBalance
      else delete payload.cBalance
    }
  }
  if ('isObsolete' in payload) {
    const rawisObsolete = payload.isObsolete
    if (rawisObsolete === undefined || rawisObsolete === null || rawisObsolete === '') {
      delete payload.isObsolete
    } else {
      const numisObsolete = typeof rawisObsolete === 'number' ? rawisObsolete : Number(rawisObsolete)
      if (Number.isFinite(numisObsolete)) payload.isObsolete = numisObsolete
      else delete payload.isObsolete
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.inventoryProvisionLineId) {
    payload.inventoryProvisionLineId = props.formData.inventoryProvisionLineId
    delete payload.numberingRuleCode
  }
  payload.inventoryProvisionHeaderId = props.masterId
  // 主表冗余码/名：左侧选中行回填（后端 Stamp 仍按主表 FK 兜底；不限人事）
  const masterRow = props.masterRow as Record<string, unknown> | null | undefined
  if (masterRow) {
    const masterCode = masterRow.inventoryProvisionHeaderCode ?? masterRow.InventoryProvisionHeaderCode
    const masterName = masterRow.inventoryProvisionHeaderName ?? masterRow.InventoryProvisionHeaderName
    if (masterCode != null && masterCode !== '' && !payload.inventoryProvisionHeaderCode) {
      payload.inventoryProvisionHeaderCode = masterCode
    }
    if (masterName != null && masterName !== '' && !payload.inventoryProvisionHeaderName) {
      payload.inventoryProvisionHeaderName = masterName
    }
    const masterPlant = masterRow.plantCode ?? masterRow.PlantCode
    if (masterPlant != null && masterPlant !== '' && !payload.plantCode) {
      payload.plantCode = masterPlant
    }
    const masterCulture = masterRow.cultureCode ?? masterRow.CultureCode
    if (masterCulture != null && masterCulture !== '' && !payload.cultureCode) {
      payload.cultureCode = masterCulture
    }
  }
  return payload
}

/** 重置表单（弹窗未 destroy 时父级 nextTick 也会调用） */
function resetFields() {
  Object.keys(formState).forEach((k) => delete formState[k])
  if (props.formData && typeof props.formData === 'object') {
    Object.assign(formState, props.formData)
  }
  applyFormDefaults(formState)
  if (!props.formData?.inventoryProvisionLineId) {
    applyScopeDefaults(formState, true)
  }
  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
:deep(.ant-tabs-content-holder) {
  min-height: 50vh;
}

:deep(.ant-tabs-tabpane) {
  min-height: 50vh;
}
</style>
