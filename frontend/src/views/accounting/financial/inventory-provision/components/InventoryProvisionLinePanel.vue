<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/inventory-provision/components -->
<!-- 文件名称：InventoryProvisionLinePanel.vue -->
<!-- 功能描述：存货跌价准备计提单据主表主表实体右侧明细 inventoryProvisionLine 独立 CRUD（按主表选中 inventoryProvisionHeaderId 分页） -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <div class="inventory-provision-line-panel flex h-full min-h-0 flex-col overflow-hidden">
    <TaktQueryBar
      v-model="queryKeyword"
      :placeholder="searchPlaceholder"
      :loading="loading"
      @search="handleSearch"
      @reset="handleQueryReset"
    >
      <template #leading>
        <a-range-picker
          v-model:value="listPeriodRange"
          picker="month"
          format="YYYY-MM"
          value-format="YYYY-MM"
          :placeholder="[t('common.page.form.periodRange'), t('common.page.form.periodRange')]"
          :disabled-date="listPeriodLimit.disabledDate"
          @calendar-change="listPeriodLimit.onCalendarChange"
          @open-change="listPeriodLimit.onOpenChange"
        />
      </template>
    </TaktQueryBar>
    <TaktToolsBar
      create-permission="accounting:financial:inventory:provision:create"
      update-permission="accounting:financial:inventory:provision:update"
      delete-permission="accounting:financial:inventory:provision:delete"
      import-permission="accounting:financial:inventory:provision:import"
      export-permission="accounting:financial:inventory:provision:export"
      :show-create="true"
      :show-update="true"
      :show-delete="true"
      :show-expand="false"
      :show-refresh="true"

      :show-import="true"
      :show-export="true"
      :show-advanced-query="true"
      :show-column-setting="true"
      :show-fullscreen="true"
      :import-disabled="!hasMasterSelection"
      :export-disabled="!hasMasterSelection"
      :import-loading="loading"
      :export-loading="loading"
      @import="handleImport"
      @export="handleExport"
      @advanced-query="handleAdvancedQuery"
      @column-setting="handleColumnSetting"
      :create-disabled="!hasMasterSelection"
      :update-disabled="updateDisabled"
      :delete-disabled="deleteDisabled"
      :create-loading="loading"
      :update-loading="loading"
      :delete-loading="loading"
      :refresh-loading="loading"
      @create="handleCreate"
      @update="handleUpdate"
      @delete="handleDelete"
      @refresh="handleRefresh"
    />
    <div
      ref="detailTableWrapRef"
      class="inventory-provision-line-panel__table-wrap min-h-0 flex-1 overflow-hidden"
    >
      <TaktSingleTable
        class="h-full min-h-0"
        :columns="columns"
        entity-scope="approval"
        :data-source="dataSource"
        :loading="loading"
        :stripe="true"
        :virtual="true"
        :row-key="getInventoryProvisionLineId"
        :row-selection="rowSelection"
        :custom-row="onClickRow"
        :visible-column-keys="visibleColumnKeys"
        id-column-key="inventoryProvisionLineId"
        :show-pagination="true"
        v-model:current="currentPage"
        v-model:page-size="pageSize"
        :total="total"
        scroll-layout="headerLineLr"
        table-mode="masterDetailDetail"
        :scroll="{ y: detailTableScrollY }"
        :show-row-selection="true"
        @change="handleTableChange"
        @pagination-change="handleMasterDetailPaginationChange"
        @resize-column="handleResizeColumn"
      >
        <template #summary>
          <a-table-summary fixed>
            <a-table-summary-row>
              <a-table-summary-cell :index="0" />
              <a-table-summary-cell
                v-for="cell in summaryCells"
                :key="cell.key"
                :index="cell.index"
              >
                <span class="text-sm font-medium">{{ cell.text }}</span>
              </a-table-summary-cell>
            </a-table-summary-row>
          </a-table-summary>
        </template>
      </TaktSingleTable>
    </div>
    <TaktModal
      v-model:open="formVisible"
      :title="formTitle"
      :width="formModalWidthPx"
      :confirm-loading="formLoading"
      @ok="handleFormSubmit"
      @cancel="handleFormCancel"
    >
      <InventoryProvisionLineForm
        ref="formRef"
        :form-data="formData"
        :master-id="masterInventoryProvisionHeaderId"
        :master-row="selecmedMasterRow"
        :loading="formLoading"
      />
    </TaktModal>

    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      storage-key="takt-query-fields-accounting-financial-inventory-provision-inventory-provision-line"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('cultureCode')">
      <a-form-item :label="pi.queryLabel('cultureCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.cultureCode"
          dict-type="sys_culture_code"
          :placeholder="pi.queryPh('cultureCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('inventoryProvisionCode')">
      <a-form-item :label="pi.queryLabel('inventoryProvisionCode')">
        <a-input
          v-model:value="advancedQueryForm.inventoryProvisionCode"
          :placeholder="pi.queryPh('inventoryProvisionCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('lineNumber')">
      <a-form-item :label="pi.queryLabel('lineNumber')">
        <a-input-number
          v-model:value="advancedQueryForm.lineNumber"
          :placeholder="pi.queryPh('lineNumber', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('itemType')">
      <a-form-item :label="pi.queryLabel('itemType')">
        <a-input
          v-model:value="advancedQueryForm.itemType"
          :placeholder="pi.queryPh('itemType', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('division')">
      <a-form-item :label="pi.queryLabel('division')">
        <a-input
          v-model:value="advancedQueryForm.division"
          :placeholder="pi.queryPh('division', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('category')">
      <a-form-item :label="pi.queryLabel('category')">
        <a-input
          v-model:value="advancedQueryForm.category"
          :placeholder="pi.queryPh('category', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('modelGroup')">
      <a-form-item :label="pi.queryLabel('modelGroup')">
        <a-input
          v-model:value="advancedQueryForm.modelGroup"
          :placeholder="pi.queryPh('modelGroup', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('materialCode')">
      <a-form-item :label="pi.queryLabel('materialCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.materialCode"
          api-url="TaktMaterialPlants/options"
          :placeholder="pi.queryPh('materialCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('materialDescription')">
      <a-form-item :label="pi.queryLabel('materialDescription')">
        <a-textarea
          v-model:value="advancedQueryForm.materialDescription"
          :placeholder="pi.queryPh('materialDescription', 'optional')"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('modelCode')">
      <a-form-item :label="pi.queryLabel('modelCode')">
        <a-input
          v-model:value="advancedQueryForm.modelCode"
          :placeholder="pi.queryPh('modelCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('valuation')">
      <a-form-item :label="pi.queryLabel('valuation')">
        <TaktSelect
          v-model:value="advancedQueryForm.valuation"
          dict-type="logistics_materials_valuation_class"
          :placeholder="pi.queryPh('valuation', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('unitCode')">
      <a-form-item :label="pi.queryLabel('unitCode')">
        <a-input
          v-model:value="advancedQueryForm.unitCode"
          :placeholder="pi.queryPh('unitCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('stockQuantity')">
      <a-form-item :label="pi.queryLabel('stockQuantity')">
        <a-input-number
          v-model:value="advancedQueryForm.stockQuantity"
          :placeholder="pi.queryPh('stockQuantity', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('unitCost')">
      <a-form-item :label="pi.queryLabel('unitCost')">
        <a-input-number
          v-model:value="advancedQueryForm.unitCost"
          :placeholder="pi.queryPh('unitCost', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('extendedCost')">
      <a-form-item :label="pi.queryLabel('extendedCost')">
        <a-input-number
          v-model:value="advancedQueryForm.extendedCost"
          :placeholder="pi.queryPh('extendedCost', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('sellablePrice')">
      <a-form-item :label="pi.queryLabel('sellablePrice')">
        <a-input-number
          v-model:value="advancedQueryForm.sellablePrice"
          :placeholder="pi.queryPh('sellablePrice', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('normalQty')">
      <a-form-item :label="pi.queryLabel('normalQty')">
        <a-input-number
          v-model:value="advancedQueryForm.normalQty"
          :placeholder="pi.queryPh('normalQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('bStockQty')">
      <a-form-item :label="pi.queryLabel('bStockQty')">
        <a-input-number
          v-model:value="advancedQueryForm.bStockQty"
          :placeholder="pi.queryPh('bStockQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('bReserveRatio')">
      <a-form-item :label="pi.queryLabel('bReserveRatio')">
        <a-input-number
          v-model:value="advancedQueryForm.bReserveRatio"
          :placeholder="pi.queryPh('bReserveRatio', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('cStockQty')">
      <a-form-item :label="pi.queryLabel('cStockQty')">
        <a-input-number
          v-model:value="advancedQueryForm.cStockQty"
          :placeholder="pi.queryPh('cStockQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('cReserveRatio')">
      <a-form-item :label="pi.queryLabel('cReserveRatio')">
        <a-input-number
          v-model:value="advancedQueryForm.cReserveRatio"
          :placeholder="pi.queryPh('cReserveRatio', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('agingReserve')">
      <a-form-item :label="pi.queryLabel('agingReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.agingReserve"
          :placeholder="pi.queryPh('agingReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('nrvReserve')">
      <a-form-item :label="pi.queryLabel('nrvReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.nrvReserve"
          :placeholder="pi.queryPh('nrvReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('finalReserve')">
      <a-form-item :label="pi.queryLabel('finalReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.finalReserve"
          :placeholder="pi.queryPh('finalReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('adjustmentsReserve')">
      <a-form-item :label="pi.queryLabel('adjustmentsReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.adjustmentsReserve"
          :placeholder="pi.queryPh('adjustmentsReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('bStockReserve')">
      <a-form-item :label="pi.queryLabel('bStockReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.bStockReserve"
          :placeholder="pi.queryPh('bStockReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('cStockReserve')">
      <a-form-item :label="pi.queryLabel('cStockReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.cStockReserve"
          :placeholder="pi.queryPh('cStockReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalReserve')">
      <a-form-item :label="pi.queryLabel('totalReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.totalReserve"
          :placeholder="pi.queryPh('totalReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('currentReserve')">
      <a-form-item :label="pi.queryLabel('currentReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.currentReserve"
          :placeholder="pi.queryPh('currentReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('addReserveRequired')">
      <a-form-item :label="pi.queryLabel('addReserveRequired')">
        <a-input-number
          v-model:value="advancedQueryForm.addReserveRequired"
          :placeholder="pi.queryPh('addReserveRequired', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aStockQty1Year')">
      <a-form-item :label="pi.queryLabel('aStockQty1Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aStockQty1Year"
          :placeholder="pi.queryPh('aStockQty1Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aStockQty2Year')">
      <a-form-item :label="pi.queryLabel('aStockQty2Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aStockQty2Year"
          :placeholder="pi.queryPh('aStockQty2Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aStockQty3Year')">
      <a-form-item :label="pi.queryLabel('aStockQty3Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aStockQty3Year"
          :placeholder="pi.queryPh('aStockQty3Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aStockQty4Year')">
      <a-form-item :label="pi.queryLabel('aStockQty4Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aStockQty4Year"
          :placeholder="pi.queryPh('aStockQty4Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aStockQty5Year')">
      <a-form-item :label="pi.queryLabel('aStockQty5Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aStockQty5Year"
          :placeholder="pi.queryPh('aStockQty5Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aStockQty6Year')">
      <a-form-item :label="pi.queryLabel('aStockQty6Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aStockQty6Year"
          :placeholder="pi.queryPh('aStockQty6Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aStockQty7Year')">
      <a-form-item :label="pi.queryLabel('aStockQty7Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aStockQty7Year"
          :placeholder="pi.queryPh('aStockQty7Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aStockQty8Year')">
      <a-form-item :label="pi.queryLabel('aStockQty8Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aStockQty8Year"
          :placeholder="pi.queryPh('aStockQty8Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aStockQty9Year')">
      <a-form-item :label="pi.queryLabel('aStockQty9Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aStockQty9Year"
          :placeholder="pi.queryPh('aStockQty9Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aStockQty10Year')">
      <a-form-item :label="pi.queryLabel('aStockQty10Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aStockQty10Year"
          :placeholder="pi.queryPh('aStockQty10Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('reserveAmount')">
      <a-form-item :label="pi.queryLabel('reserveAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.reserveAmount"
          :placeholder="pi.queryPh('reserveAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aBalance1Year')">
      <a-form-item :label="pi.queryLabel('aBalance1Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aBalance1Year"
          :placeholder="pi.queryPh('aBalance1Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aBalance2Year')">
      <a-form-item :label="pi.queryLabel('aBalance2Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aBalance2Year"
          :placeholder="pi.queryPh('aBalance2Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aBalance3Year')">
      <a-form-item :label="pi.queryLabel('aBalance3Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aBalance3Year"
          :placeholder="pi.queryPh('aBalance3Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aBalance4Year')">
      <a-form-item :label="pi.queryLabel('aBalance4Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aBalance4Year"
          :placeholder="pi.queryPh('aBalance4Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aBalance5Year')">
      <a-form-item :label="pi.queryLabel('aBalance5Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aBalance5Year"
          :placeholder="pi.queryPh('aBalance5Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aBalance6Year')">
      <a-form-item :label="pi.queryLabel('aBalance6Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aBalance6Year"
          :placeholder="pi.queryPh('aBalance6Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aBalance7Year')">
      <a-form-item :label="pi.queryLabel('aBalance7Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aBalance7Year"
          :placeholder="pi.queryPh('aBalance7Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aBalance8Year')">
      <a-form-item :label="pi.queryLabel('aBalance8Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aBalance8Year"
          :placeholder="pi.queryPh('aBalance8Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aBalance9Year')">
      <a-form-item :label="pi.queryLabel('aBalance9Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aBalance9Year"
          :placeholder="pi.queryPh('aBalance9Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('aBalance10Year')">
      <a-form-item :label="pi.queryLabel('aBalance10Year')">
        <a-input-number
          v-model:value="advancedQueryForm.aBalance10Year"
          :placeholder="pi.queryPh('aBalance10Year', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('bBalance')">
      <a-form-item :label="pi.queryLabel('bBalance')">
        <a-input-number
          v-model:value="advancedQueryForm.bBalance"
          :placeholder="pi.queryPh('bBalance', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('cBalance')">
      <a-form-item :label="pi.queryLabel('cBalance')">
        <a-input-number
          v-model:value="advancedQueryForm.cBalance"
          :placeholder="pi.queryPh('cBalance', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isObsolete')">
      <a-form-item :label="pi.queryLabel('isObsolete')">
        <TaktSelect
          v-model:value="advancedQueryForm.isObsolete"
          dict-type="sys_yes_no"
          :placeholder="pi.queryPh('isObsolete', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('createdAtStart')">
      <a-form-item :label="pi.queryLabel('createdAtStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.createdAtStart"
          :placeholder="pi.queryPh('createdAtStart', 'select')"
          value-format="YYYY-MM-DD HH:mm:ss"
            show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('createdAtEnd')">
      <a-form-item :label="pi.queryLabel('createdAtEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.createdAtEnd"
          :placeholder="pi.queryPh('createdAtEnd', 'select')"
          value-format="YYYY-MM-DD HH:mm:ss"
            show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('extField')">
      <a-form-item
        name="extField"
        class="takt-form-item-ext-field"
        :label-col="{ style: { width: 'auto', maxWidth: 'none', flex: '0 0 auto' } }"
        :wrapper-col="{ style: { flex: '1 1 0', minWidth: 0 } }"
      >
        <template #label>
          <span class="takt-form-ext-field-label">
            <a-tooltip
              :title="t('common.page.entity.extfieldhint')"
              placement="top"
            >
              <span class="takt-form-label-hint-icon"><RiQuestionLine class="takt-remix-icon" /></span>
            </a-tooltip>
            <span>{{ pi.queryLabel('extField') }}</span>
          </span>
        </template>
        <a-textarea
          v-model:value="advancedQueryForm.extField"
          :placeholder="t('common.page.form.placeholder.extfield')"
            :rows="4"
            show-count
            :maxlength="400"
            allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('remark')">
      <a-form-item :label="pi.queryLabel('remark')">
        <a-textarea
          v-model:value="advancedQueryForm.remark"
          :placeholder="pi.queryPh('remark', 'optional')"
            :rows="4"
            show-count
            :maxlength="400"
            allow-clear
        />
      </a-form-item>
      </div>
      </template>
    </TaktQueryDrawer>
    <!-- 导入对话框 -->
    <TaktModal
      v-model:open="importVisible"
      :title="t('common.dialog.title.import', { entity: pi.self() })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        v-if="importVisible"
        :entity-i18n-key="INVENTORYPROVISIONLINE_SELF_I18N_KEY"
        file-type="xlsx"
        :sheet-name="excelNames.sheet"
        :template-file-name="excelNames.fileBase"
        :download-template="handleDownloadTemplate"
        :import-file="handleImportFile"
        :max-size="10"
        :max-rows="1000"
        @success="handleImportSuccess"
      />
    </TaktModal>
    <TaktColumnDrawer
      v-model:open="columnSettingVisible"
      :columns="columns"
      :checked-keys="visibleColumnKeys"
      id-column-key="inventoryProvisionLineId"
      action-column-key="action"
      entity-scope="approval"
      table-mode="masterDetailDetail"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
/**
 * 存货跌价准备计提单据主表子表 inventoryProvisionLine 右栏面板
 * @module views/accounting/financial/inventory-provision/components
 */
import { message, Modal } from 'ant-design-vue'
import { readTemplateBlob, readErrorMessage } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { useI18n } from 'vue-i18n'
import { useListPeriodQuery } from '@/composables/useListPeriodQuery'
import { measureHeaderLineLrTableScrollY } from '@/composables/useTaktHeaderLineLrScrollY'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import { TAKT_TABLE_SCROLL_Y_MIN } from '@/utils/tableScroll'
import { getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import {
  filterMergedColumnsByDefaultVisible,
  filterTableColumnsByVisibleKeys,
  mergeDefaultColumns,
  normalizeUserTableColumns,
} from '@/utils/tableColumns'
import { formatSummaryValue } from '@/components/business/TaktEditableTable/editableTableUtils'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'
import InventoryProvisionLineForm from './InventoryProvisionLineForm.vue'
import { useInventoryProvisionHeaderMasterContext } from '../composables/useInventoryProvisionHeaderMasterContext'
import {
  getInventoryProvisionLineList,
  getInventoryProvisionLineById,
  createInventoryProvisionLine,
  updateInventoryProvisionLine,
  deleteInventoryProvisionLineById,
  deleteInventoryProvisionLineBatch,
  getInventoryProvisionLineTemplate,
  importInventoryProvisionLine,
  exportInventoryProvisionLine,
} from '@/api/accounting/financial/inventoryProvisionLine.api'
import type { InventoryProvisionLine, InventoryProvisionLineQuery } from '@/types/accounting/financial/inventoryProvisionLine.types'

import {
  useInventoryProvisionLineI18n,
  INVENTORYPROVISIONLINE_DEFAULT_VISIBLE_COLUMN_KEYS,
  INVENTORYPROVISIONLINE_SUMMARY_SUM_FIELDS,
  INVENTORYPROVISIONLINE_QUERY_STRING_FIELDS,
  INVENTORYPROVISIONLINE_QUERY_FIELDS,
  INVENTORYPROVISIONLINE_SELF_I18N_KEY,
} from '../composables/useInventoryProvisionLineI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useInventoryProvisionLineI18n()

const { t } = useI18n()
const { selecmedMasterRow } = useInventoryProvisionHeaderMasterContext()

/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktInventoryProvisionLine')
/** 快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() }),
)

const loading = ref(false)

/** 子表滚动区容器（扣除查询/工具栏后剩余高度） */
const detailTableWrapRef = ref<HTMLElement | null>(null)
/** 子表 scroll.y（按 __table-wrap 实测，避免沿用主表共享高度导致双滚动条） */
const detailTableScrollY = ref(TAKT_TABLE_SCROLL_Y_MIN)
let detailTableScrollResizeObserver: ResizeObserver | null = null

/** 按子表容器重算 scroll.y（扣除表头 + 汇总行，避免合计被裁切或双滚动条） */
function recalcDetailTableScrollY(): void {
  const wrap = detailTableWrapRef.value
  if (!wrap) {
    return
  }
  detailTableScrollY.value = measureHeaderLineLrTableScrollY(wrap, { reserveSummaryRow: true })
}

/** 监听子表容器尺寸变化 */
function startDetailTableScrollObserve(): void {
  stopDetailTableScrollObserve()
  recalcDetailTableScrollY()
  const wrap = detailTableWrapRef.value
  if (!wrap) {
    return
  }
  detailTableScrollResizeObserver = new ResizeObserver(() => {
    recalcDetailTableScrollY()
  })
  detailTableScrollResizeObserver.observe(wrap)
}

/** 停止监听子表容器尺寸 */
function stopDetailTableScrollObserve(): void {
  detailTableScrollResizeObserver?.disconnect()
  detailTableScrollResizeObserver = null
}
const dataSource = ref<InventoryProvisionLine[]>([])
const currentPage = ref(getTaktDefaultPageIndex())
const pageSize = ref(getTaktDefaultPageSize())
const total = ref(0)
const queryKeyword = ref('')

/** 查询栏期间（默认当前月；创建日期） */
const {
  range: listPeriodRange,
  limit: listPeriodLimit,
  reset: resetListPeriod,
  hasPeriod: hasListPeriod,
  applyDateRange: applyListPeriodDate,
} = useListPeriodQuery()

/** 将查询栏期间写入 createdAtStart / createdAtEnd */
function applyListPeriod(query: object): void {
  applyListPeriodDate(query, 'createdAtStart', 'createdAtEnd')
}

const selecmedRow = ref<InventoryProvisionLine | null>(null)
const selecmedRows = ref<InventoryProvisionLine[]>([])
const selecmedRowKeys = ref<(string | number)[]>([])
const formVisible = ref(false)
const formTitle = ref('')
const formData = ref<Partial<InventoryProvisionLine>>({})
const formLoading = ref(false)
const formRef = ref()
/** 表单弹窗宽度：（视口 − 左侧菜单）× 80% */
const formModalWidthPx = useTaktContentModalWidth()


const advancedQueryVisible = ref(false)
/**
 * 是否存在任一业务查询条件（分页除外）；无参时不请求列表/导出
 * @returns {boolean}
 */
function hasAnyListQueryFilter(): boolean {
  const kw = (queryKeyword.value ?? '').trim()
  if (kw.length > 0) {
    return true
  }
  if (hasListPeriod()) {
    return true
  }
  const form = advancedQueryForm.value
  for (const key of INVENTORYPROVISIONLINE_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    return true
  }
  if (form.stockQuantity !== undefined && form.stockQuantity !== null) {
    return true
  }
  if (form.unitCost !== undefined && form.unitCost !== null) {
    return true
  }
  if (form.extendedCost !== undefined && form.extendedCost !== null) {
    return true
  }
  if (form.sellablePrice !== undefined && form.sellablePrice !== null) {
    return true
  }
  if (form.normalQty !== undefined && form.normalQty !== null) {
    return true
  }
  if (form.bStockQty !== undefined && form.bStockQty !== null) {
    return true
  }
  if (form.bReserveRatio !== undefined && form.bReserveRatio !== null) {
    return true
  }
  if (form.cStockQty !== undefined && form.cStockQty !== null) {
    return true
  }
  if (form.cReserveRatio !== undefined && form.cReserveRatio !== null) {
    return true
  }
  if (form.agingReserve !== undefined && form.agingReserve !== null) {
    return true
  }
  if (form.nrvReserve !== undefined && form.nrvReserve !== null) {
    return true
  }
  if (form.finalReserve !== undefined && form.finalReserve !== null) {
    return true
  }
  if (form.adjustmentsReserve !== undefined && form.adjustmentsReserve !== null) {
    return true
  }
  if (form.bStockReserve !== undefined && form.bStockReserve !== null) {
    return true
  }
  if (form.cStockReserve !== undefined && form.cStockReserve !== null) {
    return true
  }
  if (form.totalReserve !== undefined && form.totalReserve !== null) {
    return true
  }
  if (form.currentReserve !== undefined && form.currentReserve !== null) {
    return true
  }
  if (form.addReserveRequired !== undefined && form.addReserveRequired !== null) {
    return true
  }
  if (form.aStockQty1Year !== undefined && form.aStockQty1Year !== null) {
    return true
  }
  if (form.aStockQty2Year !== undefined && form.aStockQty2Year !== null) {
    return true
  }
  if (form.aStockQty3Year !== undefined && form.aStockQty3Year !== null) {
    return true
  }
  if (form.aStockQty4Year !== undefined && form.aStockQty4Year !== null) {
    return true
  }
  if (form.aStockQty5Year !== undefined && form.aStockQty5Year !== null) {
    return true
  }
  if (form.aStockQty6Year !== undefined && form.aStockQty6Year !== null) {
    return true
  }
  if (form.aStockQty7Year !== undefined && form.aStockQty7Year !== null) {
    return true
  }
  if (form.aStockQty8Year !== undefined && form.aStockQty8Year !== null) {
    return true
  }
  if (form.aStockQty9Year !== undefined && form.aStockQty9Year !== null) {
    return true
  }
  if (form.aStockQty10Year !== undefined && form.aStockQty10Year !== null) {
    return true
  }
  if (form.reserveAmount !== undefined && form.reserveAmount !== null) {
    return true
  }
  if (form.aBalance1Year !== undefined && form.aBalance1Year !== null) {
    return true
  }
  if (form.aBalance2Year !== undefined && form.aBalance2Year !== null) {
    return true
  }
  if (form.aBalance3Year !== undefined && form.aBalance3Year !== null) {
    return true
  }
  if (form.aBalance4Year !== undefined && form.aBalance4Year !== null) {
    return true
  }
  if (form.aBalance5Year !== undefined && form.aBalance5Year !== null) {
    return true
  }
  if (form.aBalance6Year !== undefined && form.aBalance6Year !== null) {
    return true
  }
  if (form.aBalance7Year !== undefined && form.aBalance7Year !== null) {
    return true
  }
  if (form.aBalance8Year !== undefined && form.aBalance8Year !== null) {
    return true
  }
  if (form.aBalance9Year !== undefined && form.aBalance9Year !== null) {
    return true
  }
  if (form.aBalance10Year !== undefined && form.aBalance10Year !== null) {
    return true
  }
  if (form.bBalance !== undefined && form.bBalance !== null) {
    return true
  }
  if (form.cBalance !== undefined && form.cBalance !== null) {
    return true
  }
  if (form.isObsolete !== undefined && form.isObsolete !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(INVENTORYPROVISIONLINE_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof INVENTORYPROVISIONLINE_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    lineNumber: undefined as number | undefined,
    stockQuantity: undefined as number | undefined,
    unitCost: undefined as number | undefined,
    extendedCost: undefined as number | undefined,
    sellablePrice: undefined as number | undefined,
    normalQty: undefined as number | undefined,
    bStockQty: undefined as number | undefined,
    bReserveRatio: undefined as number | undefined,
    cStockQty: undefined as number | undefined,
    cReserveRatio: undefined as number | undefined,
    agingReserve: undefined as number | undefined,
    nrvReserve: undefined as number | undefined,
    finalReserve: undefined as number | undefined,
    adjustmentsReserve: undefined as number | undefined,
    bStockReserve: undefined as number | undefined,
    cStockReserve: undefined as number | undefined,
    totalReserve: undefined as number | undefined,
    currentReserve: undefined as number | undefined,
    addReserveRequired: undefined as number | undefined,
    aStockQty1Year: undefined as number | undefined,
    aStockQty2Year: undefined as number | undefined,
    aStockQty3Year: undefined as number | undefined,
    aStockQty4Year: undefined as number | undefined,
    aStockQty5Year: undefined as number | undefined,
    aStockQty6Year: undefined as number | undefined,
    aStockQty7Year: undefined as number | undefined,
    aStockQty8Year: undefined as number | undefined,
    aStockQty9Year: undefined as number | undefined,
    aStockQty10Year: undefined as number | undefined,
    reserveAmount: undefined as number | undefined,
    aBalance1Year: undefined as number | undefined,
    aBalance2Year: undefined as number | undefined,
    aBalance3Year: undefined as number | undefined,
    aBalance4Year: undefined as number | undefined,
    aBalance5Year: undefined as number | undefined,
    aBalance6Year: undefined as number | undefined,
    aBalance7Year: undefined as number | undefined,
    aBalance8Year: undefined as number | undefined,
    aBalance9Year: undefined as number | undefined,
    aBalance10Year: undefined as number | undefined,
    bBalance: undefined as number | undefined,
    cBalance: undefined as number | undefined,
    isObsolete: undefined as number | undefined,  }
}
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
const visibleQueryFieldKeys = ref<string[]>([])

/** 高级查询字段元数据 */
const queryFieldsMeta = computed(() =>
  INVENTORYPROVISIONLINE_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
)

function handleAdvancedQuery() {
  advancedQueryVisible.value = true
}

function handleAdvancedQuerySubmit() {
  advancedQueryVisible.value = false
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

function handleAdvancedQueryReset() {
  advancedQueryForm.value = createEmptyAdvancedQueryForm()
}
const columnSettingVisible = ref(false)
/** 表格当前可见列 key */
const visibleColumnKeys = ref<string[]>([...INVENTORYPROVISIONLINE_DEFAULT_VISIBLE_COLUMN_KEYS])

function handleColumnSetting() {
  columnSettingVisible.value = true
}

function handleColumnKeysChange(keys: string[]) {
  visibleColumnKeys.value = keys
}

function handleColumnSettingReset() {
  visibleColumnKeys.value = [...INVENTORYPROVISIONLINE_DEFAULT_VISIBLE_COLUMN_KEYS]
}
const importVisible = ref(false)

const entityIdName = 'inventoryProvisionLineId'
const masterInventoryProvisionHeaderId = computed((): string => {
  const id = (selecmedMasterRow.value as Record<string, unknown> | null)?.['inventoryProvisionHeaderId']
  return id != null ? String(id) : ''
})
const hasMasterSelection = computed(() => masterInventoryProvisionHeaderId.value !== '')
const updateDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length !== 1)
const deleteDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length === 0)

function getInventoryProvisionLineId(record: InventoryProvisionLine | Record<string, unknown>): string {
  return String((record as InventoryProvisionLine)?.[entityIdName] ?? '')
}

function getInventoryProvisionLineField(record: InventoryProvisionLine | Record<string, unknown>, field: string): unknown {
  return (record as InventoryProvisionLine)?.[field as keyof InventoryProvisionLine]
}

const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'inventoryProvisionLineId',
    key: 'inventoryProvisionLineId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'inventoryProvisionLineId') ?? ''),
  },
  {
    title: pi.label('inventoryProvisionHeaderId'),
    dataIndex: 'inventoryProvisionHeaderId',
    key: 'inventoryProvisionHeaderId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'inventoryProvisionHeaderId') ?? ''),
  },
  {
    title: pi.label('inventoryProvisionCode'),
    dataIndex: 'inventoryProvisionCode',
    key: 'inventoryProvisionCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'inventoryProvisionCode') ?? ''),
  },
  {
    title: pi.label('lineNumber'),
    dataIndex: 'lineNumber',
    key: 'lineNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'lineNumber') ?? ''),
  },
  {
    title: pi.label('itemType'),
    dataIndex: 'itemType',
    key: 'itemType',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'itemType') ?? ''),
  },
  {
    title: pi.label('division'),
    dataIndex: 'division',
    key: 'division',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'division') ?? ''),
  },
  {
    title: pi.label('category'),
    dataIndex: 'category',
    key: 'category',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'category') ?? ''),
  },
  {
    title: pi.label('modelGroup'),
    dataIndex: 'modelGroup',
    key: 'modelGroup',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'modelGroup') ?? ''),
  },
  {
    title: pi.label('materialCode'),
    dataIndex: 'materialCode',
    key: 'materialCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'materialCode') ?? ''),
  },
  {
    title: pi.label('materialDescription'),
    dataIndex: 'materialDescription',
    key: 'materialDescription',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'materialDescription') ?? ''),
  },
  {
    title: pi.label('modelCode'),
    dataIndex: 'modelCode',
    key: 'modelCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'modelCode') ?? ''),
  },
  {
    title: pi.label('valuation'),
    dataIndex: 'valuation',
    key: 'valuation',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'valuation') ?? ''),
  },
  {
    title: pi.label('unitCode'),
    dataIndex: 'unitCode',
    key: 'unitCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'unitCode') ?? ''),
  },
  {
    title: pi.label('stockQuantity'),
    dataIndex: 'stockQuantity',
    key: 'stockQuantity',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'stockQuantity') ?? ''),
  },
  {
    title: pi.label('unitCost'),
    dataIndex: 'unitCost',
    key: 'unitCost',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'unitCost') ?? ''),
  },
  {
    title: pi.label('extendedCost'),
    dataIndex: 'extendedCost',
    key: 'extendedCost',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'extendedCost') ?? ''),
  },
  {
    title: pi.label('sellablePrice'),
    dataIndex: 'sellablePrice',
    key: 'sellablePrice',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'sellablePrice') ?? ''),
  },
  {
    title: pi.label('normalQty'),
    dataIndex: 'normalQty',
    key: 'normalQty',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'normalQty') ?? ''),
  },
  {
    title: pi.label('bStockQty'),
    dataIndex: 'bStockQty',
    key: 'bStockQty',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'bStockQty') ?? ''),
  },
  {
    title: pi.label('bReserveRatio'),
    dataIndex: 'bReserveRatio',
    key: 'bReserveRatio',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'bReserveRatio') ?? ''),
  },
  {
    title: pi.label('cStockQty'),
    dataIndex: 'cStockQty',
    key: 'cStockQty',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'cStockQty') ?? ''),
  },
  {
    title: pi.label('cReserveRatio'),
    dataIndex: 'cReserveRatio',
    key: 'cReserveRatio',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'cReserveRatio') ?? ''),
  },
  {
    title: pi.label('agingReserve'),
    dataIndex: 'agingReserve',
    key: 'agingReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'agingReserve') ?? ''),
  },
  {
    title: pi.label('nrvReserve'),
    dataIndex: 'nrvReserve',
    key: 'nrvReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'nrvReserve') ?? ''),
  },
  {
    title: pi.label('finalReserve'),
    dataIndex: 'finalReserve',
    key: 'finalReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'finalReserve') ?? ''),
  },
  {
    title: pi.label('adjustmentsReserve'),
    dataIndex: 'adjustmentsReserve',
    key: 'adjustmentsReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'adjustmentsReserve') ?? ''),
  },
  {
    title: pi.label('bStockReserve'),
    dataIndex: 'bStockReserve',
    key: 'bStockReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'bStockReserve') ?? ''),
  },
  {
    title: pi.label('cStockReserve'),
    dataIndex: 'cStockReserve',
    key: 'cStockReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'cStockReserve') ?? ''),
  },
  {
    title: pi.label('totalReserve'),
    dataIndex: 'totalReserve',
    key: 'totalReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'totalReserve') ?? ''),
  },
  {
    title: pi.label('currentReserve'),
    dataIndex: 'currentReserve',
    key: 'currentReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'currentReserve') ?? ''),
  },
  {
    title: pi.label('addReserveRequired'),
    dataIndex: 'addReserveRequired',
    key: 'addReserveRequired',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'addReserveRequired') ?? ''),
  },
  {
    title: pi.label('aStockQty1Year'),
    dataIndex: 'aStockQty1Year',
    key: 'aStockQty1Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aStockQty1Year') ?? ''),
  },
  {
    title: pi.label('aStockQty2Year'),
    dataIndex: 'aStockQty2Year',
    key: 'aStockQty2Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aStockQty2Year') ?? ''),
  },
  {
    title: pi.label('aStockQty3Year'),
    dataIndex: 'aStockQty3Year',
    key: 'aStockQty3Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aStockQty3Year') ?? ''),
  },
  {
    title: pi.label('aStockQty4Year'),
    dataIndex: 'aStockQty4Year',
    key: 'aStockQty4Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aStockQty4Year') ?? ''),
  },
  {
    title: pi.label('aStockQty5Year'),
    dataIndex: 'aStockQty5Year',
    key: 'aStockQty5Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aStockQty5Year') ?? ''),
  },
  {
    title: pi.label('aStockQty6Year'),
    dataIndex: 'aStockQty6Year',
    key: 'aStockQty6Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aStockQty6Year') ?? ''),
  },
  {
    title: pi.label('aStockQty7Year'),
    dataIndex: 'aStockQty7Year',
    key: 'aStockQty7Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aStockQty7Year') ?? ''),
  },
  {
    title: pi.label('aStockQty8Year'),
    dataIndex: 'aStockQty8Year',
    key: 'aStockQty8Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aStockQty8Year') ?? ''),
  },
  {
    title: pi.label('aStockQty9Year'),
    dataIndex: 'aStockQty9Year',
    key: 'aStockQty9Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aStockQty9Year') ?? ''),
  },
  {
    title: pi.label('aStockQty10Year'),
    dataIndex: 'aStockQty10Year',
    key: 'aStockQty10Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aStockQty10Year') ?? ''),
  },
  {
    title: pi.label('reserveAmount'),
    dataIndex: 'reserveAmount',
    key: 'reserveAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'reserveAmount') ?? ''),
  },
  {
    title: pi.label('aBalance1Year'),
    dataIndex: 'aBalance1Year',
    key: 'aBalance1Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aBalance1Year') ?? ''),
  },
  {
    title: pi.label('aBalance2Year'),
    dataIndex: 'aBalance2Year',
    key: 'aBalance2Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aBalance2Year') ?? ''),
  },
  {
    title: pi.label('aBalance3Year'),
    dataIndex: 'aBalance3Year',
    key: 'aBalance3Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aBalance3Year') ?? ''),
  },
  {
    title: pi.label('aBalance4Year'),
    dataIndex: 'aBalance4Year',
    key: 'aBalance4Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aBalance4Year') ?? ''),
  },
  {
    title: pi.label('aBalance5Year'),
    dataIndex: 'aBalance5Year',
    key: 'aBalance5Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aBalance5Year') ?? ''),
  },
  {
    title: pi.label('aBalance6Year'),
    dataIndex: 'aBalance6Year',
    key: 'aBalance6Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aBalance6Year') ?? ''),
  },
  {
    title: pi.label('aBalance7Year'),
    dataIndex: 'aBalance7Year',
    key: 'aBalance7Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aBalance7Year') ?? ''),
  },
  {
    title: pi.label('aBalance8Year'),
    dataIndex: 'aBalance8Year',
    key: 'aBalance8Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aBalance8Year') ?? ''),
  },
  {
    title: pi.label('aBalance9Year'),
    dataIndex: 'aBalance9Year',
    key: 'aBalance9Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aBalance9Year') ?? ''),
  },
  {
    title: pi.label('aBalance10Year'),
    dataIndex: 'aBalance10Year',
    key: 'aBalance10Year',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'aBalance10Year') ?? ''),
  },
  {
    title: pi.label('bBalance'),
    dataIndex: 'bBalance',
    key: 'bBalance',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'bBalance') ?? ''),
  },
  {
    title: pi.label('cBalance'),
    dataIndex: 'cBalance',
    key: 'cBalance',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'cBalance') ?? ''),
  },
  {
    title: pi.label('isObsolete'),
    dataIndex: 'isObsolete',
    key: 'isObsolete',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: InventoryProvisionLine }) =>
      String(getInventoryProvisionLineField(record, 'isObsolete') ?? ''),
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'accounting:financial:inventory:provision:update',
        onClick: (record: InventoryProvisionLine) => void handleEdit(record),
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'accounting:financial:inventory:provision:delete',
        onClick: (record: InventoryProvisionLine) => void handleDeleteOne(record),
      },
    ],
  }),
])

/** 与 TaktSingleTable 展示列对齐（用于汇总行单元格） */
const resolvedSummaryColumns = computed(() => {
  const userCols = normalizeUserTableColumns(columns.value)
  const merged = mergeDefaultColumns(userCols, t, true, 'approval')
  const keys = visibleColumnKeys.value
  if (keys.length > 0) {
    return filterTableColumnsByVisibleKeys(merged, keys, merged)
  }
  return filterMergedColumnsByDefaultVisible(merged, userCols, {
    idColumnKey: 'inventoryProvisionLineId',
    actionColumnKey: 'action',
    tableMode: 'masterDetailDetail',
    entityScope: 'approval',
  })
})

const summarySumFieldSet = new Set<string>(INVENTORYPROVISIONLINE_SUMMARY_SUM_FIELDS)

/** 汇总行首列文案 */
const summaryLabel = computed(() => t('components.business.page.editabletable.summarylabel'))

/** 汇总行单元格（index 与 a-table 列序一致：0=行选择，1..n=展示列） */
const summaryCells = computed(() => {
  const cells: Array<{ key: string; text: string; index: number }> = []
  resolvedSummaryColumns.value.forEach((col, columnIndex) => {
    const key = String(col.key ?? columnIndex)
    let text = ''
    if (columnIndex === 0) {
      text = summaryLabel.value
    } else if (isSummarySumField(key)) {
      text = formatSummaryFieldTotal(key)
    }
    cells.push({
      key,
      text,
      index: columnIndex + 1,
    })
  })
  return cells
})

/** 是否参与当前页合计 */
function isSummarySumField(field: string): boolean {
  return summarySumFieldSet.has(field)
}

/** 当前页 dataSource 各合计列求和 */
const summaryFieldTotals = computed(() => {
  const totals = Object.fromEntries(
    INVENTORYPROVISIONLINE_SUMMARY_SUM_FIELDS.map((field) => [field, 0]),
  ) as Record<(typeof INVENTORYPROVISIONLINE_SUMMARY_SUM_FIELDS)[number], number>
  for (const row of dataSource.value) {
    for (const field of INVENTORYPROVISIONLINE_SUMMARY_SUM_FIELDS) {
      const num = Number(getInventoryProvisionLineField(row, field))
      if (Number.isFinite(num)) {
        totals[field] += num
      }
    }
  }
  return totals
})

/** 格式化合计单元格展示值 */
function formatSummaryFieldTotal(field: string): string {
  if (!isSummarySumField(field)) {
    return ''
  }
  return formatSummaryValue(summaryFieldTotals.value[field as keyof typeof summaryFieldTotals.value])
}
const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: InventoryProvisionLine[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: InventoryProvisionLine, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (selecmedRow.value && getInventoryProvisionLineId(selecmedRow.value) === getInventoryProvisionLineId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: InventoryProvisionLine[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  },
}))

/**
 * 行点击选中（与左主表 masterCustomRow 一致，联动 rowSelection）
 * @param record 行数据
 */
function onClickRow(record: InventoryProvisionLine) {
  const key = getInventoryProvisionLineId(record)
  return {
    onClick: () => {
      selecmedRowKeys.value = [key]
      selecmedRows.value = [record]
      selecmedRow.value = record
    },
    class: selecmedRowKeys.value.includes(key)
      ? 'takt-header-line-table-row-selecmed cursor-pointer'
      : 'cursor-pointer',
  }
}

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {InventoryProvisionLineQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<InventoryProvisionLineQuery>): InventoryProvisionLineQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: InventoryProvisionLineQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    inventoryProvisionHeaderId: masterInventoryProvisionHeaderId.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof InventoryProvisionLineQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of INVENTORYPROVISIONLINE_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    query.lineNumber = form.lineNumber
  }
  if (form.stockQuantity !== undefined && form.stockQuantity !== null) {
    query.stockQuantity = form.stockQuantity
  }
  if (form.unitCost !== undefined && form.unitCost !== null) {
    query.unitCost = form.unitCost
  }
  if (form.extendedCost !== undefined && form.extendedCost !== null) {
    query.extendedCost = form.extendedCost
  }
  if (form.sellablePrice !== undefined && form.sellablePrice !== null) {
    query.sellablePrice = form.sellablePrice
  }
  if (form.normalQty !== undefined && form.normalQty !== null) {
    query.normalQty = form.normalQty
  }
  if (form.bStockQty !== undefined && form.bStockQty !== null) {
    query.bStockQty = form.bStockQty
  }
  if (form.bReserveRatio !== undefined && form.bReserveRatio !== null) {
    query.bReserveRatio = form.bReserveRatio
  }
  if (form.cStockQty !== undefined && form.cStockQty !== null) {
    query.cStockQty = form.cStockQty
  }
  if (form.cReserveRatio !== undefined && form.cReserveRatio !== null) {
    query.cReserveRatio = form.cReserveRatio
  }
  if (form.agingReserve !== undefined && form.agingReserve !== null) {
    query.agingReserve = form.agingReserve
  }
  if (form.nrvReserve !== undefined && form.nrvReserve !== null) {
    query.nrvReserve = form.nrvReserve
  }
  if (form.finalReserve !== undefined && form.finalReserve !== null) {
    query.finalReserve = form.finalReserve
  }
  if (form.adjustmentsReserve !== undefined && form.adjustmentsReserve !== null) {
    query.adjustmentsReserve = form.adjustmentsReserve
  }
  if (form.bStockReserve !== undefined && form.bStockReserve !== null) {
    query.bStockReserve = form.bStockReserve
  }
  if (form.cStockReserve !== undefined && form.cStockReserve !== null) {
    query.cStockReserve = form.cStockReserve
  }
  if (form.totalReserve !== undefined && form.totalReserve !== null) {
    query.totalReserve = form.totalReserve
  }
  if (form.currentReserve !== undefined && form.currentReserve !== null) {
    query.currentReserve = form.currentReserve
  }
  if (form.addReserveRequired !== undefined && form.addReserveRequired !== null) {
    query.addReserveRequired = form.addReserveRequired
  }
  if (form.aStockQty1Year !== undefined && form.aStockQty1Year !== null) {
    query.aStockQty1Year = form.aStockQty1Year
  }
  if (form.aStockQty2Year !== undefined && form.aStockQty2Year !== null) {
    query.aStockQty2Year = form.aStockQty2Year
  }
  if (form.aStockQty3Year !== undefined && form.aStockQty3Year !== null) {
    query.aStockQty3Year = form.aStockQty3Year
  }
  if (form.aStockQty4Year !== undefined && form.aStockQty4Year !== null) {
    query.aStockQty4Year = form.aStockQty4Year
  }
  if (form.aStockQty5Year !== undefined && form.aStockQty5Year !== null) {
    query.aStockQty5Year = form.aStockQty5Year
  }
  if (form.aStockQty6Year !== undefined && form.aStockQty6Year !== null) {
    query.aStockQty6Year = form.aStockQty6Year
  }
  if (form.aStockQty7Year !== undefined && form.aStockQty7Year !== null) {
    query.aStockQty7Year = form.aStockQty7Year
  }
  if (form.aStockQty8Year !== undefined && form.aStockQty8Year !== null) {
    query.aStockQty8Year = form.aStockQty8Year
  }
  if (form.aStockQty9Year !== undefined && form.aStockQty9Year !== null) {
    query.aStockQty9Year = form.aStockQty9Year
  }
  if (form.aStockQty10Year !== undefined && form.aStockQty10Year !== null) {
    query.aStockQty10Year = form.aStockQty10Year
  }
  if (form.reserveAmount !== undefined && form.reserveAmount !== null) {
    query.reserveAmount = form.reserveAmount
  }
  if (form.aBalance1Year !== undefined && form.aBalance1Year !== null) {
    query.aBalance1Year = form.aBalance1Year
  }
  if (form.aBalance2Year !== undefined && form.aBalance2Year !== null) {
    query.aBalance2Year = form.aBalance2Year
  }
  if (form.aBalance3Year !== undefined && form.aBalance3Year !== null) {
    query.aBalance3Year = form.aBalance3Year
  }
  if (form.aBalance4Year !== undefined && form.aBalance4Year !== null) {
    query.aBalance4Year = form.aBalance4Year
  }
  if (form.aBalance5Year !== undefined && form.aBalance5Year !== null) {
    query.aBalance5Year = form.aBalance5Year
  }
  if (form.aBalance6Year !== undefined && form.aBalance6Year !== null) {
    query.aBalance6Year = form.aBalance6Year
  }
  if (form.aBalance7Year !== undefined && form.aBalance7Year !== null) {
    query.aBalance7Year = form.aBalance7Year
  }
  if (form.aBalance8Year !== undefined && form.aBalance8Year !== null) {
    query.aBalance8Year = form.aBalance8Year
  }
  if (form.aBalance9Year !== undefined && form.aBalance9Year !== null) {
    query.aBalance9Year = form.aBalance9Year
  }
  if (form.aBalance10Year !== undefined && form.aBalance10Year !== null) {
    query.aBalance10Year = form.aBalance10Year
  }
  if (form.bBalance !== undefined && form.bBalance !== null) {
    query.bBalance = form.bBalance
  }
  if (form.cBalance !== undefined && form.cBalance !== null) {
    query.cBalance = form.cBalance
  }
  if (form.isObsolete !== undefined && form.isObsolete !== null) {
    query.isObsolete = form.isObsolete
  }
  applyListPeriod(query)
  return query
}

async function loadData() {
  if (!hasMasterSelection.value) {
    dataSource.value = []
    total.value = 0
    selecmedRowKeys.value = []
    selecmedRows.value = []
    selecmedRow.value = null
    return
  }
  loading.value = true
  try {
    const res = await getInventoryProvisionLineList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
    dataSource.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

function reload() {
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

/** 主表选中变更时自动加载子表 */
watch(masterInventoryProvisionHeaderId, () => {
  reload()
}, { immediate: true })

/** 租户/公司切换时刷新子表 */
useTableRefresh(loadData)

onMounted(() => {
  startDetailTableScrollObserve()
})

onBeforeUnmount(() => {
  stopDetailTableScrollObserve()
})

watch(
  () => loading.value,
  (isLoading) => {
    if (!isLoading) {
      void nextTick(() => recalcDetailTableScrollY())
    }
  },
)

watch(
  () => [dataSource.value.length, visibleColumnKeys.value.join(',')],
  () => {
    void nextTick(() => recalcDetailTableScrollY())
  },
)

watch(hasMasterSelection, (selecmed) => {
  if (selecmed) {
    void nextTick(() => startDetailTableScrollObserve())
  }
})

function handleSearch() {
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

function handleQueryReset() {
  queryKeyword.value = ''
  resetListPeriod()
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

function handleCreate() {
  if (!hasMasterSelection.value) {
    message.warning(t('common.status.empty'))
    return
  }
  formTitle.value = t('common.dialog.title.create', { entity: pi.self() })
  formData.value = {}
  formVisible.value = true
}

async function handleEdit(record: InventoryProvisionLine) {
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await getInventoryProvisionLineById(getInventoryProvisionLineId(record))
    formData.value = detail ? { ...detail } : { ...record }
    formVisible.value = true
  } finally {
    formLoading.value = false
  }
}

function handleUpdate() {
  if (selecmedRow.value) {
    void handleEdit(selecmedRow.value)
  } else {
    message.warning(t('common.tip.select.to.action', {
      action: t('common.page.button.edit'),
      entity: pi.self(),
    }))
  }
}

async function handleFormSubmit() {
  const refInst = formRef.value
  if (!refInst?.validate) return
  try {
    await refInst.validate()
  } catch {
    return
  }
  formLoading.value = true
  try {
    const payload = refInst.getValues?.()
    const id = formData.value?.inventoryProvisionLineId
    if (id) {
      await updateInventoryProvisionLine(id, payload)
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createInventoryProvisionLine(payload)
      message.success(t('common.feedback.created', { target: pi.self() }))
    }
    formVisible.value = false
    await loadData()
  } finally {
    formLoading.value = false
  }
}

function handleFormCancel() {
  formVisible.value = false
}

async function handleDeleteOne(record: InventoryProvisionLine) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', {
      entity: pi.self(),
      name: t('common.tip.this.target', { target: pi.self() }),
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      await deleteInventoryProvisionLineById(getInventoryProvisionLineId(record))
      message.success(t('common.feedback.deleted', { target: pi.self() }))
      await loadData()
    },
  })
}

async function handleDelete() {
  if (!hasMasterSelection.value || selecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', {
      action: t('common.page.button.delete'),
      entity: pi.self(),
    }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', {
      entity: pi.self(),
      count: selecmedRows.value.length,
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = selecmedRows.value.map((r) => getInventoryProvisionLineId(r)).filter(Boolean)
      await deleteInventoryProvisionLineBatch(ids)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
      await loadData()
    },
  })
}

function handleRefresh() {
  void loadData()
}

/** 打开导入对话框 */
function handleImport() {
  if (!hasMasterSelection.value) {
      message.warning(t('common.status.empty'))
      return
    }
  importVisible.value = true
}

/** 下载导入模板 Excel */
async function handleDownloadTemplate(sheetName?: string, fileName?: string): Promise<Blob> {
  const res = await getInventoryProvisionLineTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importInventoryProvisionLine(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  void loadData()
  if (result.fail === 0 && result.success > 0) {
    setTimeout(() => { importVisible.value = false }, 2000)
  }
}

/** 关闭导入对话框 */
function handleImportCancel() {
  importVisible.value = false
}
async function handleExport() {
  if (!hasMasterSelection.value) {
    message.warning(t('common.status.empty'))
    return
  }
  try {
    loading.value = true
    if (!hasAnyListQueryFilter()) {
      return
    }
    const exportMeta = await exportInventoryProvisionLine(
      buildListQuery({ pageIndex: 1, pageSize: 100000 }),
      excelNames.sheet,
      excelNames.fileBase
    )
    const ts = new Date()
    const pad = (n: number, w = 2) => String(n).padStart(w, '0')
    const fallbackBase = `${excelNames.fileBase}_${ts.getFullYear()}${pad(ts.getMonth() + 1)}${pad(ts.getDate())}${pad(ts.getHours())}${pad(ts.getMinutes())}${pad(ts.getSeconds())}`
    const fileName = resolveExportDownloadFileName({
      contentDisposition: (exportMeta as { contentDisposition?: string | null }).contentDisposition ?? null,
      contentType: (exportMeta as { contentType?: string | null }).contentType ?? null,
      fallbackBase,
    })
    const blob = (exportMeta as { blob?: Blob }).blob ?? (exportMeta as Blob)
    const url = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = fileName
    link.style.display = 'none'
    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)
    setTimeout(() => window.URL.revokeObjectURL(url), 100)
    message.success(t('common.feedback.export.success', { target: pi.self() }))
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
function handleTableChange() {}

function handleResizeColumn() {}

/**
 * 主子表内嵌分页变更
 * @param page 页码
 * @param size 每页条数
 */
function handleMasterDetailPaginationChange(page: number, size: number) {
  currentPage.value = page
  pageSize.value = size
  void loadData()
}

defineExpose({ reload, loadData })
</script>
