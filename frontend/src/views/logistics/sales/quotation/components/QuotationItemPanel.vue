<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/sales/quotation/components -->
<!-- 文件名称：QuotationItemPanel.vue -->
<!-- 功能描述：销售报价下栏 Product CRUD；选中成品行后展示 Header→Product→Component/Operation/Mold 关联；成本汇总落在 Product -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <div class="quotation-item-panel flex h-full min-h-0 flex-col overflow-hidden">
    <!-- ========== 中层：Header→Product ========== -->
    <div class="quotation-item-panel__product flex min-h-[200px] max-h-[42%] shrink-0 flex-col overflow-hidden">
      <div class="mb-1 text-xs font-medium text-text-secondary">
        {{ t('logistics.sales.quotation.page.productSectionTitle') }}
      </div>
      <TaktQueryBar
        v-model="queryKeyword"
        :placeholder="searchPlaceholder"
        :loading="loading"
        @search="handleSearch"
        @reset="handleQueryReset"
      />
      <TaktToolsBar
        create-permission="logistics:sales:quotation:create"
        update-permission="logistics:sales:quotation:update"
        delete-permission="logistics:sales:quotation:delete"
        import-permission="logistics:sales:quotation:import"
        export-permission="logistics:sales:quotation:export"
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
        class="quotation-item-panel__table-wrap min-h-0 flex-1 overflow-hidden"
      >
      <TaktSingleTable
        class="h-full min-h-0"
        :columns="columns"
        entity-scope="company"
        :data-source="dataSource"
        :loading="loading"
        :stripe="true"
        :virtual="true"
        :row-key="getSalesQuotationProductId"
        :row-selection="rowSelection"
        :custom-row="onClickRow"
        :visible-column-keys="visibleColumnKeys"
        id-column-key="salesQuotationProductId"
        :show-pagination="true"
        v-model:current="currentPage"
        v-model:page-size="pageSize"
        :total="total"
        scroll-layout="lineTbDetail"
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
    </div>
    <!-- ========== 下层：Product→Component / Operation / Mold（汇总在 Product） ========== -->
    <div class="quotation-item-panel__assoc mt-2 flex min-h-[260px] flex-1 flex-col overflow-hidden border-t border-border pt-2">
      <div class="mb-1 shrink-0 text-xs font-medium text-text-secondary">
        {{ t('logistics.sales.quotation.page.assocSectionTitle') }}
      </div>
      <template v-if="activeProductId && selecmedRow">
        <div class="mb-2 flex flex-wrap items-end gap-3 shrink-0">
          <div>
            <div class="mb-1 text-xs text-text-secondary">{{ pi.label('unitCostMoving') }}</div>
            <span class="text-sm font-medium">{{ getSalesQuotationProductField(selecmedRow, 'unitCostMoving') ?? 0 }}</span>
          </div>
          <div>
            <div class="mb-1 text-xs text-text-secondary">{{ pi.label('unitCostStandard') }}</div>
            <span class="text-sm font-medium">{{ getSalesQuotationProductField(selecmedRow, 'unitCostStandard') ?? 0 }}</span>
          </div>
          <div>
            <div class="mb-1 text-xs text-text-secondary">{{ pi.label('unitCostPurchase') }}</div>
            <span class="text-sm font-medium">{{ getSalesQuotationProductField(selecmedRow, 'unitCostPurchase') ?? 0 }}</span>
          </div>
          <div>
            <div class="mb-1 text-xs text-text-secondary">{{ pi.label('suggestedUnitPriceMoving') }}</div>
            <span class="text-sm font-medium">{{ getSalesQuotationProductField(selecmedRow, 'suggestedUnitPriceMoving') ?? 0 }}</span>
          </div>
          <div>
            <div class="mb-1 text-xs text-text-secondary">{{ pi.label('suggestedUnitPriceStandard') }}</div>
            <span class="text-sm font-medium">{{ getSalesQuotationProductField(selecmedRow, 'suggestedUnitPriceStandard') ?? 0 }}</span>
          </div>
          <div>
            <div class="mb-1 text-xs text-text-secondary">{{ pi.label('suggestedUnitPricePurchase') }}</div>
            <span class="text-sm font-medium">{{ getSalesQuotationProductField(selecmedRow, 'suggestedUnitPricePurchase') ?? 0 }}</span>
          </div>
          <div>
            <div class="mb-1 text-xs text-text-secondary">{{ pi.label('profitAmountMoving') }}</div>
            <span class="text-sm font-medium">{{ getSalesQuotationProductField(selecmedRow, 'profitAmountMoving') ?? 0 }}</span>
          </div>
          <div>
            <div class="mb-1 text-xs text-text-secondary">{{ pi.label('profitAmountStandard') }}</div>
            <span class="text-sm font-medium">{{ getSalesQuotationProductField(selecmedRow, 'profitAmountStandard') ?? 0 }}</span>
          </div>
          <div>
            <div class="mb-1 text-xs text-text-secondary">{{ pi.label('profitAmountPurchase') }}</div>
            <span class="text-sm font-medium">{{ getSalesQuotationProductField(selecmedRow, 'profitAmountPurchase') ?? 0 }}</span>
          </div>
          <div>
            <div class="mb-1 text-xs text-text-secondary">
              {{ t('logistics.sales.quotation.page.profitRate') }}
            </div>
            <a-input-number
              v-model:value="profitRateDraftMap[activeProductId]"
              :min="0"
              :precision="2"
              style="width: 120px"
            />
          </div>
          <a-button
            v-permission="'logistics:sales:quotation:update'"
            class="takt-button-calculate"
            size="small"
            :loading="!!profitRateSavingMap[activeProductId]"
            @click="handleSaveProfitRate(selecmedRow!)"
          >
            {{ t('logistics.sales.quotation.page.saveProfitRate') }}
          </a-button>
        </div>
        <a-spin
          :spinning="!!expandedDetailLoadingMap[activeProductId]"
          class="min-h-0 flex-1"
        >
          <a-tabs
            v-model:activeKey="assocActiveTab"
            size="small"
            class="quotation-item-panel__assoc-tabs h-full min-h-0"
          >
            <a-tab-pane
              key="components"
              :tab="`${t('logistics.sales.quotation.page.tabComponents')} (${activeComponents.length})`"
            >
              <a-table
                v-if="(activeComponents ?? []).length > 0"
                size="small"
                bordered
                virtual
                :pagination="false"
                :scroll="{ x: 1600, y: 220 }"
                :row-key="(r: SalesQuotationComponent) => {
                  const id = String(r.salesQuotationComponentId ?? '').trim()
                  return id && id !== '0' ? id : `${r.lineNumber}-${r.componentCode ?? ''}`
                }"
                :columns="componentColumns"
                :data-source="activeComponents"
              />
              <a-empty
                v-else
                :description="t('logistics.sales.quotation.page.componentsEmpty')"
              />
            </a-tab-pane>
            <a-tab-pane
              key="operations"
              :tab="`${t('logistics.sales.quotation.page.tabOperations')} (${activeOperations.length})`"
            >
              <a-table
                v-if="(activeOperations ?? []).length > 0"
                size="small"
                bordered
                virtual
                :pagination="false"
                :scroll="{ x: 1100, y: 220 }"
                :row-key="(r: SalesQuotationOperation) => {
                  const id = String(r.salesQuotationOperationId ?? '').trim()
                  return id && id !== '0' ? id : `${r.lineNumber}-${r.workCenter ?? ''}`
                }"
                :columns="operationColumns"
                :data-source="activeOperations"
              />
              <a-empty
                v-else
                :description="t('logistics.sales.quotation.page.operationsEmpty')"
              />
            </a-tab-pane>
            <a-tab-pane
              key="molds"
              :tab="`${t('logistics.sales.quotation.page.tabMolds')} (${activeMoldDrafts.length})`"
            >
              <div class="mb-2 flex flex-wrap gap-2">
                <a-button
                  v-permission="'logistics:sales:quotation:update'"
                  size="small"
                  @click="handleAddMoldRow(selecmedRow!)"
                >
                  {{ t('common.page.button.create') }}
                </a-button>
                <a-button
                  v-permission="'logistics:sales:quotation:update'"
                  type="primary"
                  size="small"
                  :loading="!!moldSavingMap[activeProductId]"
                  @click="handleSaveMolds(selecmedRow!)"
                >
                  {{ t('logistics.sales.quotation.page.saveMolds') }}
                </a-button>
              </div>
              <a-table
                v-if="(activeMoldDrafts ?? []).length > 0"
                size="small"
                bordered
                :pagination="false"
                :scroll="{ x: 1200, y: 220 }"
                :row-key="(r: MoldEditRow) => r.clientKey"
                :columns="moldColumns"
                :data-source="activeMoldDrafts"
              >
                <template #bodyCell="{ column, record: moldRow, index }">
                  <template v-if="column.key === 'lineNumber'">
                    {{ moldRow.lineNumber }}
                  </template>
                  <template v-else-if="column.key === 'moldCode'">
                    <a-input
                      v-model:value="moldRow.moldCode"
                      :maxlength="40"
                      allow-clear
                    />
                  </template>
                  <template v-else-if="column.key === 'moldDescription'">
                    <a-input
                      v-model:value="moldRow.moldDescription"
                      :maxlength="70"
                      allow-clear
                    />
                  </template>
                  <template v-else-if="column.key === 'moldQuantity'">
                    <a-input-number
                      :value="1"
                      :precision="0"
                      style="width: 100%"
                      disabled
                    />
                  </template>
                  <template v-else-if="column.key === 'moldUnitPrice'">
                    <a-input-number
                      v-model:value="moldRow.moldUnitPrice"
                      :min="0"
                      :precision="5"
                      style="width: 100%"
                    />
                  </template>
                  <template v-else-if="column.key === 'moldAmount'">
                    <a-input-number
                      v-model:value="moldRow.moldAmount"
                      :min="0"
                      :precision="5"
                      style="width: 100%"
                    />
                  </template>
                  <template v-else-if="column.key === 'amortizationQuantity'">
                    <a-input-number
                      v-model:value="moldRow.amortizationQuantity"
                      :min="0"
                      :precision="5"
                      style="width: 100%"
                    />
                  </template>
                  <template v-else-if="column.key === 'unitMoldCost'">
                    <a-input-number
                      v-model:value="moldRow.unitMoldCost"
                      :min="0"
                      :precision="5"
                      style="width: 100%"
                    />
                  </template>
                  <template v-else-if="column.key === 'action'">
                    <a-button
                      v-permission="'logistics:sales:quotation:update'"
                      type="link"
                      danger
                      size="small"
                      @click="handleRemoveMoldRow(selecmedRow!, index)"
                    >
                      {{ t('common.page.button.delete') }}
                    </a-button>
                  </template>
                </template>
              </a-table>
              <a-empty
                v-else
                :description="t('logistics.sales.quotation.page.moldsEmpty')"
              />
            </a-tab-pane>
          </a-tabs>
        </a-spin>
      </template>
      <div
        v-else
        class="flex h-full min-h-[120px] items-center justify-center text-sm text-text-secondary"
      >
        {{ t('logistics.sales.quotation.page.productAssocEmpty') }}
      </div>
    </div>
    <TaktModal
      v-model:open="formVisible"
      :title="formTitle"
      :width="formModalWidthPx"
      :confirm-loading="formLoading"
      @ok="handleFormSubmit"
      @cancel="handleFormCancel"
    >
      <SalesQuotationProductForm
        ref="formRef"
        :form-data="formData"
        :master-id="masterSalesQuotationId"
        :master-row="selecmedMasterRow"
        :loading="formLoading"
      />
    </TaktModal>

    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      storage-key="takt-query-fields-logistics-sales-quotation-quotation-item"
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
      <div v-show="isFieldVisible('salesQuotationCode')">
      <a-form-item :label="pi.queryLabel('salesQuotationCode')">
        <a-input
          v-model:value="advancedQueryForm.salesQuotationCode"
          :placeholder="pi.queryPh('salesQuotationCode', 'required')"
          show-count
          :maxlength="20"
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
      <div v-show="isFieldVisible('materialSpecification')">
      <a-form-item :label="pi.queryLabel('materialSpecification')">
        <a-input
          v-model:value="advancedQueryForm.materialSpecification"
          :placeholder="pi.queryPh('materialSpecification', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('salesUnit')">
      <a-form-item :label="pi.queryLabel('salesUnit')">
        <TaktSelect
          v-model:value="advancedQueryForm.salesUnit"
          dict-type="logistics_materials_unit_of_measure_code"
          :placeholder="pi.queryPh('salesUnit', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('quotationQuantity')">
      <a-form-item :label="pi.queryLabel('quotationQuantity')">
        <a-input-number
          v-model:value="advancedQueryForm.quotationQuantity"
          :placeholder="pi.queryPh('quotationQuantity', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('salesPerUnit')">
      <a-form-item :label="pi.queryLabel('salesPerUnit')">
        <TaktSelect
          v-model:value="advancedQueryForm.salesPerUnit"
          dict-type="logistics_materials_price_unit_param"
          :placeholder="pi.queryPh('salesPerUnit', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('quotationUnitPrice')">
      <a-form-item :label="pi.queryLabel('quotationUnitPrice')">
        <a-input-number
          v-model:value="advancedQueryForm.quotationUnitPrice"
          :placeholder="pi.queryPh('quotationUnitPrice', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('discountRate')">
      <a-form-item :label="pi.queryLabel('discountRate')">
        <TaktSelect
          v-model:value="advancedQueryForm.discountRate"
          dict-type="logistics_sales_discount_rate_param"
          :placeholder="pi.queryPh('discountRate', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('discountAmount')">
      <a-form-item :label="pi.queryLabel('discountAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.discountAmount"
          :placeholder="pi.queryPh('discountAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxCode')">
      <a-form-item :label="pi.queryLabel('taxCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.taxCode"
          api-url="TaktTaxCodes/options"
          :placeholder="pi.queryPh('taxCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxIncludedAmount')">
      <a-form-item :label="pi.queryLabel('taxIncludedAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.taxIncludedAmount"
          :placeholder="pi.queryPh('taxIncludedAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('untaxedAmount')">
      <a-form-item :label="pi.queryLabel('untaxedAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.untaxedAmount"
          :placeholder="pi.queryPh('untaxedAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxAmount')">
      <a-form-item :label="pi.queryLabel('taxAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.taxAmount"
          :placeholder="pi.queryPh('taxAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('quotationAmountMoving')">
      <a-form-item :label="pi.queryLabel('quotationAmountMoving')">
        <a-input-number
          v-model:value="advancedQueryForm.quotationAmountMoving"
          :placeholder="pi.queryPh('quotationAmountMoving', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('quotationAmountStandard')">
      <a-form-item :label="pi.queryLabel('quotationAmountStandard')">
        <a-input-number
          v-model:value="advancedQueryForm.quotationAmountStandard"
          :placeholder="pi.queryPh('quotationAmountStandard', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('quotationAmountPurchase')">
      <a-form-item :label="pi.queryLabel('quotationAmountPurchase')">
        <a-input-number
          v-model:value="advancedQueryForm.quotationAmountPurchase"
          :placeholder="pi.queryPh('quotationAmountPurchase', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('pricingDateStart')">
      <a-form-item :label="pi.queryLabel('pricingDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.pricingDateStart"
          :placeholder="pi.queryPh('pricingDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('pricingDateEnd')">
      <a-form-item :label="pi.queryLabel('pricingDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.pricingDateEnd"
          :placeholder="pi.queryPh('pricingDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('grossWeight')">
      <a-form-item :label="pi.queryLabel('grossWeight')">
        <a-input-number
          v-model:value="advancedQueryForm.grossWeight"
          :placeholder="pi.queryPh('grossWeight', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netWeight')">
      <a-form-item :label="pi.queryLabel('netWeight')">
        <a-input-number
          v-model:value="advancedQueryForm.netWeight"
          :placeholder="pi.queryPh('netWeight', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('weightUnit')">
      <a-form-item :label="pi.queryLabel('weightUnit')">
        <TaktSelect
          v-model:value="advancedQueryForm.weightUnit"
          dict-type="logistics_materials_unit_of_measure_code"
          :placeholder="pi.queryPh('weightUnit', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('volume')">
      <a-form-item :label="pi.queryLabel('volume')">
        <a-input-number
          v-model:value="advancedQueryForm.volume"
          :placeholder="pi.queryPh('volume', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('volumeUnit')">
      <a-form-item :label="pi.queryLabel('volumeUnit')">
        <TaktSelect
          v-model:value="advancedQueryForm.volumeUnit"
          dict-type="logistics_materials_unit_of_measure_code"
          :placeholder="pi.queryPh('volumeUnit', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('profitCenterCode')">
      <a-form-item :label="pi.queryLabel('profitCenterCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.profitCenterCode"
          api-url="TaktProfitCenters/options"
          :placeholder="pi.queryPh('profitCenterCode', 'select')"
          allow-clear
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
        :entity-i18n-key="SALESQUOTATIONPRODUCT_SELF_I18N_KEY"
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
      id-column-key="salesQuotationProductId"
      action-column-key="action"
      entity-scope="company"
      table-mode="masterDetailDetail"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
/**
 * Takt销售报价实体子表 salesQuotationProduct 右栏面板
 * @module views/logistics/sales/quotation/components
 */
import { message, Modal } from 'ant-design-vue'
import type { TableColumnsType } from 'ant-design-vue'
import { useI18n } from 'vue-i18n'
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
import SalesQuotationProductForm from './QuotationProductForm.vue'
import { useSalesQuotationMasterContext } from '../composables/useQuotationMasterContext'
import {
  getSalesQuotationProductList,
  getSalesQuotationProductById,
  createSalesQuotationProduct,
  updateSalesQuotationProduct,
  deleteSalesQuotationProductById,
  deleteSalesQuotationProductBatch,
  getSalesQuotationProductTemplate,
  importSalesQuotationProduct,
  exportSalesQuotationProduct,
} from '@/api/logistics/sales/quotationProduct.api'
import {
  getSalesQuotationComponentsByProductId,
  getSalesQuotationOperationsByProductId,
  getSalesQuotationMoldsByProductId,
  updateSalesQuotationProductProfitRate,
  saveSalesQuotationMolds,
} from '@/api/logistics/sales/quotationHeader.api'
import type { SalesQuotationProduct, SalesQuotationProductQuery } from '@/types/logistics/sales/quotationProduct.types'
import type { SalesQuotationComponent } from '@/types/logistics/sales/quotationComponent.types'
import type { SalesQuotationOperation } from '@/types/logistics/sales/quotationOperation.types'
import type { SalesQuotationMold } from '@/types/logistics/sales/quotationMold.types'

/** 模具明细编辑行（含临时 clientKey） */
type MoldEditRow = {
  clientKey: string
  lineNumber: number
  moldCode: string
  moldDescription?: string
  moldQuantity: number
  moldUnitPrice: number
  moldAmount: number
  amortizationQuantity: number
  unitMoldCost: number
}

import {
  useSalesQuotationProductI18n,
  SALESQUOTATIONPRODUCT_DEFAULT_VISIBLE_COLUMN_KEYS,
  SALESQUOTATIONPRODUCT_SUMMARY_SUM_FIELDS,
  SALESQUOTATIONPRODUCT_QUERY_STRING_FIELDS,
  SALESQUOTATIONPRODUCT_QUERY_FIELDS,
  SALESQUOTATIONPRODUCT_SELF_I18N_KEY,
} from '../composables/useQuotationProductI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useSalesQuotationProductI18n()

const { t } = useI18n()
const { selecmedMasterRow } = useSalesQuotationMasterContext()

/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktSalesQuotationProduct')
/** 快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() }),
)

const loading = ref(false)

/** 关联区当前 Tab（Component / Operation / Mold） */
const assocActiveTab = ref('components')
/** 成品/半成品行 → BOM 构成明细缓存（Product→Component） */
const expandedComponentMap = reactive<Record<string, SalesQuotationComponent[]>>({})
/** 成品/半成品行 → 工序快照缓存（Product→Operation） */
const expandedOperationMap = reactive<Record<string, SalesQuotationOperation[]>>({})
/** 成品/半成品行 → 模具明细草稿（Product→Mold，可维护） */
const expandedMoldDraftMap = reactive<Record<string, MoldEditRow[]>>({})
/** 成品/半成品行 → 关联明细 loading */
const expandedDetailLoadingMap = reactive<Record<string, boolean>>({})
/** 成品/半成品行 → 利润率草稿 */
const profitRateDraftMap = reactive<Record<string, number>>({})
/** 成品/半成品行 → 保存利润率 loading */
const profitRateSavingMap = reactive<Record<string, boolean>>({})
/** 成品/半成品行 → 保存模具 loading */
const moldSavingMap = reactive<Record<string, boolean>>({})

/** BOM 构成展开表列 */
const componentColumns = computed<TableColumnsType>(() => [
  {
    title: pi.label('lineNumber'),
    dataIndex: 'lineNumber',
    key: 'lineNumber',
    width: 80,
  },
  {
    title: t('logistics.sales.quotation.page.componentCode'),
    dataIndex: 'componentCode',
    key: 'componentCode',
    width: 120,
  },
  {
    title: t('logistics.sales.quotation.page.componentDescription'),
    dataIndex: 'componentDescription',
    key: 'componentDescription',
    width: 140,
  },
  {
    title: t('logistics.sales.quotation.page.componentQuantity'),
    dataIndex: 'componentQuantity',
    key: 'componentQuantity',
    width: 100,
  },
  {
    title: t('logistics.sales.quotation.page.scrapRate'),
    dataIndex: 'scrapRate',
    key: 'scrapRate',
    width: 100,
  },
  {
    title: t('logistics.sales.quotation.page.actualComponentQuantity'),
    dataIndex: 'actualComponentQuantity',
    key: 'actualComponentQuantity',
    width: 120,
  },
  {
    title: t('logistics.sales.quotation.page.batchIndicator'),
    dataIndex: 'batchIndicator',
    key: 'batchIndicator',
    width: 90,
  },
  {
    title: t('logistics.sales.quotation.page.productionRelated'),
    dataIndex: 'productionRelated',
    key: 'productionRelated',
    width: 90,
  },
  {
    title: t('logistics.sales.quotation.page.pcbSectIndicator'),
    dataIndex: 'pcbSectIndicator',
    key: 'pcbSectIndicator',
    width: 100,
  },
  {
    title: t('logistics.sales.quotation.page.purchaseType'),
    dataIndex: 'purchaseType',
    key: 'purchaseType',
    width: 90,
  },
  {
    title: t('logistics.sales.quotation.page.specialProcurementType'),
    dataIndex: 'specialProcurementType',
    key: 'specialProcurementType',
    width: 110,
  },
  {
    title: t('logistics.sales.quotation.page.profitCenterCode'),
    dataIndex: 'profitCenterCode',
    key: 'profitCenterCode',
    width: 100,
  },
  {
    title: t('logistics.sales.quotation.page.supplierCode'),
    dataIndex: 'supplierCode',
    key: 'supplierCode',
    width: 110,
  },
  {
    title: t('logistics.sales.quotation.page.purchaseGroup'),
    dataIndex: 'purchaseGroup',
    key: 'purchaseGroup',
    width: 100,
  },
  {
    title: t('logistics.sales.quotation.page.movingAveragePrice'),
    dataIndex: 'movingAveragePrice',
    key: 'movingAveragePrice',
    width: 110,
  },
  {
    title: t('logistics.sales.quotation.page.movingPriceUnit'),
    dataIndex: 'movingPriceUnit',
    key: 'movingPriceUnit',
    width: 100,
  },
  {
    title: t('logistics.sales.quotation.page.standardPrice'),
    dataIndex: 'standardPrice',
    key: 'standardPrice',
    width: 110,
  },
  {
    title: t('logistics.sales.quotation.page.standardPriceUnit'),
    dataIndex: 'standardPriceUnit',
    key: 'standardPriceUnit',
    width: 110,
  },
  {
    title: t('logistics.sales.quotation.page.netPurchasePrice'),
    dataIndex: 'netPurchasePrice',
    key: 'netPurchasePrice',
    width: 110,
  },
  {
    title: t('logistics.sales.quotation.page.purchasePriceUnit'),
    dataIndex: 'purchasePriceUnit',
    key: 'purchasePriceUnit',
    width: 100,
  },
  {
    title: t('logistics.sales.quotation.page.materialCostMoving'),
    dataIndex: 'componentMaterialCostMoving',
    key: 'componentMaterialCostMoving',
    width: 120,
  },
  {
    title: t('logistics.sales.quotation.page.materialCostStandard'),
    dataIndex: 'componentMaterialCostStandard',
    key: 'componentMaterialCostStandard',
    width: 120,
  },
  {
    title: t('logistics.sales.quotation.page.materialCostPurchase'),
    dataIndex: 'componentMaterialCostPurchase',
    key: 'componentMaterialCostPurchase',
    width: 120,
  },
])

/** 工序展开表列（对齐 TaktSalesQuotationOperation） */
const operationColumns = computed<TableColumnsType>(() => [
  {
    title: pi.label('lineNumber'),
    dataIndex: 'lineNumber',
    key: 'lineNumber',
    width: 80,
  },
  {
    title: t('logistics.sales.quotation.page.routingCode'),
    dataIndex: 'routingCode',
    key: 'routingCode',
    width: 100,
  },
  {
    title: t('logistics.sales.quotation.page.workCenter'),
    dataIndex: 'workCenter',
    key: 'workCenter',
    width: 120,
  },
  {
    title: t('logistics.sales.quotation.page.operationDesc'),
    dataIndex: 'operationDesc',
    key: 'operationDesc',
    width: 160,
  },
  {
    title: t('logistics.sales.quotation.page.standardMinutes'),
    dataIndex: 'standardMinutes',
    key: 'standardMinutes',
    width: 100,
  },
  {
    title: t('logistics.sales.quotation.page.standardShorts'),
    dataIndex: 'standardShorts',
    key: 'standardShorts',
    width: 90,
  },
  {
    title: t('logistics.sales.quotation.page.convertedMinutes'),
    dataIndex: 'convertedMinutes',
    key: 'convertedMinutes',
    width: 100,
  },
  {
    title: t('logistics.sales.quotation.page.laborCost'),
    dataIndex: 'laborCost',
    key: 'laborCost',
    width: 100,
  },
  {
    title: t('logistics.sales.quotation.page.manufacturingCost'),
    dataIndex: 'manufacturingCost',
    key: 'manufacturingCost',
    width: 100,
  },
])

/** 模具明细列 */
const moldColumns = computed<TableColumnsType>(() => [
  {
    title: pi.label('lineNumber'),
    dataIndex: 'lineNumber',
    key: 'lineNumber',
    width: 80,
  },
  {
    title: t('logistics.sales.quotation.page.moldCode'),
    dataIndex: 'moldCode',
    key: 'moldCode',
    width: 140,
  },
  {
    title: t('logistics.sales.quotation.page.moldDescription'),
    dataIndex: 'moldDescription',
    key: 'moldDescription',
    width: 160,
  },
  {
    title: t('logistics.sales.quotation.page.moldQuantity'),
    dataIndex: 'moldQuantity',
    key: 'moldQuantity',
    width: 110,
  },
  {
    title: t('logistics.sales.quotation.page.moldUnitPrice'),
    dataIndex: 'moldUnitPrice',
    key: 'moldUnitPrice',
    width: 110,
  },
  {
    title: t('logistics.sales.quotation.page.moldAmount'),
    dataIndex: 'moldAmount',
    key: 'moldAmount',
    width: 110,
  },
  {
    title: t('logistics.sales.quotation.page.amortizationQuantity'),
    dataIndex: 'amortizationQuantity',
    key: 'amortizationQuantity',
    width: 120,
  },
  {
    title: t('logistics.sales.quotation.page.unitMoldCost'),
    dataIndex: 'unitMoldCost',
    key: 'unitMoldCost',
    width: 120,
  },
  {
    title: t('common.action.operation'),
    key: 'action',
    width: 80,
    fixed: 'right',
  },
])

/**
 * 按成品行懒加载 Product→Component/Operation/Mold 关联（对齐领域导航）
 * @param record 成品/半成品行
 * @param force 是否强制刷新缓存
 */
async function loadProductAssociations(
  record: SalesQuotationProduct | Record<string, unknown>,
  force = false,
): Promise<void> {
  const lineId = getSalesQuotationProductId(record)
  if (!lineId) {
    return
  }
  if (!force && Object.prototype.hasOwnProperty.call(expandedComponentMap, lineId)) {
    return
  }
  expandedDetailLoadingMap[lineId] = true
  try {
    const [components, operations, molds] = await Promise.all([
      getSalesQuotationComponentsByProductId(lineId),
      getSalesQuotationOperationsByProductId(lineId),
      getSalesQuotationMoldsByProductId(lineId),
    ])
    expandedComponentMap[lineId] = components
    expandedOperationMap[lineId] = operations
    expandedMoldDraftMap[lineId] = molds.map((m, idx) => mapMoldToEditRow(m, idx))
    profitRateDraftMap[lineId] = Number((record as SalesQuotationProduct).profitRate ?? 0)
  } finally {
    expandedDetailLoadingMap[lineId] = false
  }
}

/**
 * 模具实体映射为编辑行
 * @param mold 模具明细
 * @param index 序号
 * @returns {MoldEditRow}
 */
function mapMoldToEditRow(mold: SalesQuotationMold, index: number): MoldEditRow {
  const row: MoldEditRow = {
    clientKey: String(mold.salesQuotationMoldId || `mold-${index}`),
    lineNumber: Number(mold.lineNumber ?? 0) || (index + 1) * 10,
    moldCode: mold.moldCode ?? '',
    moldDescription: mold.moldDescription,
    moldQuantity: 1,
    moldUnitPrice: clampMoldPrice(mold.moldUnitPrice),
    moldAmount: clampMoldPrice(mold.moldAmount),
    amortizationQuantity: clampMoldPrice(mold.amortizationQuantity),
    unitMoldCost: clampMoldPrice(mold.unitMoldCost),
  }
  return row
}

/**
 * 模具价格与分摊产量不允许负数
 * @param value 输入值
 * @returns {number} 不小于 0 的数值
 */
function clampMoldPrice(value: unknown): number {
  const num = Number(value ?? 0)
  if (!Number.isFinite(num) || num < 0) {
    return 0
  }
  return num
}

/**
 * 新增模具编辑行
 * @param record 成品行
 */
function handleAddMoldRow(record: SalesQuotationProduct | Record<string, unknown>): void {
  const lineId = getSalesQuotationProductId(record)
  if (!lineId) {
    return
  }
  const list = expandedMoldDraftMap[lineId] ?? []
  const maxLine = list.reduce((max, row) => Math.max(max, Number(row.lineNumber ?? 0) || 0), 0)
  list.push({
    clientKey: `client-${Date.now()}-${list.length}`,
    lineNumber: maxLine > 0 ? maxLine + 10 : 10,
    moldCode: '',
    moldDescription: '',
    moldQuantity: 1,
    moldUnitPrice: 0,
    moldAmount: 0,
    amortizationQuantity: 0,
    unitMoldCost: 0,
  })
  expandedMoldDraftMap[lineId] = [...list]
}

/**
 * 删除模具编辑行
 * @param record 成品行
 * @param index 行下标
 */
function handleRemoveMoldRow(record: SalesQuotationProduct | Record<string, unknown>, index: number): void {
  const lineId = getSalesQuotationProductId(record)
  if (!lineId) {
    return
  }
  const list = [...(expandedMoldDraftMap[lineId] ?? [])]
  list.splice(index, 1)
  expandedMoldDraftMap[lineId] = list
}

/**
 * 保存模具明细并触发重算
 * @param record 成品行
 */
async function handleSaveMolds(record: SalesQuotationProduct | Record<string, unknown>): Promise<void> {
  const lineId = getSalesQuotationProductId(record)
  if (!lineId) {
    return
  }
  const items = (expandedMoldDraftMap[lineId] ?? []).map((row) => ({
    lineNumber: Number(row.lineNumber ?? 0) || 0,
    moldCode: (row.moldCode ?? '').trim(),
    moldDescription: row.moldDescription,
    moldQuantity: 1,
    moldUnitPrice: clampMoldPrice(row.moldUnitPrice),
    moldAmount: clampMoldPrice(row.moldAmount),
    amortizationQuantity: clampMoldPrice(row.amortizationQuantity),
    unitMoldCost: clampMoldPrice(row.unitMoldCost),
  }))
  moldSavingMap[lineId] = true
  try {
    await saveSalesQuotationMolds({
      salesQuotationProductId: lineId,
      items,
    })
    message.success(t('logistics.sales.quotation.page.saveMoldsSuccess'))
    delete expandedComponentMap[lineId]
    delete expandedOperationMap[lineId]
    delete expandedMoldDraftMap[lineId]
    await loadData()
    const refreshed = dataSource.value.find((row) => getSalesQuotationProductId(row) === lineId)
    if (refreshed) {
      selecmedRow.value = refreshed
      await loadProductAssociations(refreshed, true)
    }
  } finally {
    moldSavingMap[lineId] = false
  }
}

/**
 * 保存产品行利润率并触发重算（汇总落在 Product）
 * @param record 成品/半成品行
 */
async function handleSaveProfitRate(record: SalesQuotationProduct | Record<string, unknown>): Promise<void> {
  const lineId = getSalesQuotationProductId(record)
  if (!lineId) {
    return
  }
  const rate = Number(profitRateDraftMap[lineId] ?? 0)
  profitRateSavingMap[lineId] = true
  try {
    await updateSalesQuotationProductProfitRate({
      salesQuotationProductId: lineId,
      profitRate: Number.isFinite(rate) && rate >= 0 ? rate : 0,
    })
    message.success(t('logistics.sales.quotation.page.costRecalculateSuccess'))
    delete expandedComponentMap[lineId]
    delete expandedOperationMap[lineId]
    delete expandedMoldDraftMap[lineId]
    await loadData()
    const refreshed = dataSource.value.find((row) => getSalesQuotationProductId(row) === lineId)
    if (refreshed) {
      selecmedRow.value = refreshed
      await loadProductAssociations(refreshed, true)
    }
  } finally {
    profitRateSavingMap[lineId] = false
  }
}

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
const dataSource = ref<SalesQuotationProduct[]>([])
const currentPage = ref(getTaktDefaultPageIndex())
const pageSize = ref(getTaktDefaultPageSize())
const total = ref(0)
const queryKeyword = ref('')
const selecmedRow = ref<SalesQuotationProduct | null>(null)
const selecmedRows = ref<SalesQuotationProduct[]>([])
const selecmedRowKeys = ref<(string | number)[]>([])
const formVisible = ref(false)
const formTitle = ref('')
const formData = ref<Partial<SalesQuotationProduct>>({})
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
  const form = advancedQueryForm.value
  for (const key of SALESQUOTATIONPRODUCT_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    return true
  }
  if (form.quotationQuantity !== undefined && form.quotationQuantity !== null) {
    return true
  }
  if (form.salesPerUnit !== undefined && form.salesPerUnit !== null) {
    return true
  }
  if (form.quotationUnitPrice !== undefined && form.quotationUnitPrice !== null) {
    return true
  }
  if (form.discountRate !== undefined && form.discountRate !== null) {
    return true
  }
  if (form.discountAmount !== undefined && form.discountAmount !== null) {
    return true
  }
  if (form.taxIncludedAmount !== undefined && form.taxIncludedAmount !== null) {
    return true
  }
  if (form.untaxedAmount !== undefined && form.untaxedAmount !== null) {
    return true
  }
  if (form.taxAmount !== undefined && form.taxAmount !== null) {
    return true
  }
  if (form.quotationAmountMoving !== undefined && form.quotationAmountMoving !== null) {
    return true
  }
  if (form.quotationAmountStandard !== undefined && form.quotationAmountStandard !== null) {
    return true
  }
  if (form.quotationAmountPurchase !== undefined && form.quotationAmountPurchase !== null) {
    return true
  }
  if (form.grossWeight !== undefined && form.grossWeight !== null) {
    return true
  }
  if (form.netWeight !== undefined && form.netWeight !== null) {
    return true
  }
  if (form.volume !== undefined && form.volume !== null) {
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
  const form = Object.fromEntries(SALESQUOTATIONPRODUCT_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof SALESQUOTATIONPRODUCT_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    lineNumber: undefined as number | undefined,
    quotationQuantity: undefined as number | undefined,
    salesPerUnit: undefined as number | undefined,
    quotationUnitPrice: undefined as number | undefined,
    discountRate: undefined as number | undefined,
    discountAmount: undefined as number | undefined,
    taxIncludedAmount: undefined as number | undefined,
    untaxedAmount: undefined as number | undefined,
    taxAmount: undefined as number | undefined,
    quotationAmountMoving: undefined as number | undefined,
    quotationAmountStandard: undefined as number | undefined,
    quotationAmountPurchase: undefined as number | undefined,
    grossWeight: undefined as number | undefined,
    netWeight: undefined as number | undefined,
    volume: undefined as number | undefined,
    isObsolete: undefined as number | undefined,  }
}
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
const visibleQueryFieldKeys = ref<string[]>([])

/** 高级查询字段元数据 */
const queryFieldsMeta = computed(() =>
  SALESQUOTATIONPRODUCT_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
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
const visibleColumnKeys = ref<string[]>([...SALESQUOTATIONPRODUCT_DEFAULT_VISIBLE_COLUMN_KEYS])

function handleColumnSetting() {
  columnSettingVisible.value = true
}

function handleColumnKeysChange(keys: string[]) {
  visibleColumnKeys.value = keys
}

function handleColumnSettingReset() {
  visibleColumnKeys.value = [...SALESQUOTATIONPRODUCT_DEFAULT_VISIBLE_COLUMN_KEYS]
}
const importVisible = ref(false)

const entityIdName = 'salesQuotationProductId'
const masterSalesQuotationId = computed((): string => {
  const id = (selecmedMasterRow.value as Record<string, unknown> | null)?.['salesQuotationHeaderId']
  return id != null ? String(id) : ''
})
const hasMasterSelection = computed(() => masterSalesQuotationId.value !== '')
const updateDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length !== 1)
const deleteDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length === 0)

function getSalesQuotationProductId(record: SalesQuotationProduct | Record<string, unknown>): string {
  return String((record as SalesQuotationProduct)?.[entityIdName] ?? '')
}

/** 当前选中成品行 Id（驱动关联区 Product→…） */
const activeProductId = computed(() => (selecmedRow.value ? getSalesQuotationProductId(selecmedRow.value) : ''))
/** 当前 Product→Component */
const activeComponents = computed(() => (activeProductId.value ? (expandedComponentMap[activeProductId.value] ?? []) : []))
/** 当前 Product→Operation */
const activeOperations = computed(() => (activeProductId.value ? (expandedOperationMap[activeProductId.value] ?? []) : []))
/** 当前 Product→Mold 草稿 */
const activeMoldDrafts = computed(() => (activeProductId.value ? (expandedMoldDraftMap[activeProductId.value] ?? []) : []))

function getSalesQuotationProductField(record: SalesQuotationProduct | Record<string, unknown>, field: string): unknown {
  return (record as SalesQuotationProduct)?.[field as keyof SalesQuotationProduct]
}

const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'salesQuotationProductId',
    key: 'salesQuotationProductId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'salesQuotationProductId') ?? ''),
  },
  {
    title: pi.label('salesQuotationHeaderId'),
    dataIndex: 'salesQuotationHeaderId',
    key: 'salesQuotationHeaderId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'salesQuotationHeaderId') ?? ''),
  },
  {
    title: pi.label('salesQuotationCode'),
    dataIndex: 'salesQuotationCode',
    key: 'salesQuotationCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'salesQuotationCode') ?? ''),
  },
  {
    title: pi.label('lineNumber'),
    dataIndex: 'lineNumber',
    key: 'lineNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'lineNumber') ?? ''),
  },
  {
    title: pi.label('modelCode'),
    dataIndex: 'modelCode',
    key: 'modelCode',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'modelCode') ?? ''),
  },
  {
    title: pi.label('materialCode'),
    dataIndex: 'materialCode',
    key: 'materialCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'materialCode') ?? ''),
  },
  {
    title: pi.label('materialDescription'),
    dataIndex: 'materialDescription',
    key: 'materialDescription',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'materialDescription') ?? ''),
  },
  {
    title: pi.label('materialSpecification'),
    dataIndex: 'materialSpecification',
    key: 'materialSpecification',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'materialSpecification') ?? ''),
  },
  {
    title: pi.label('hsCode'),
    dataIndex: 'hsCode',
    key: 'hsCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'hsCode') ?? ''),
  },
  {
    title: pi.label('salesUnit'),
    dataIndex: 'salesUnit',
    key: 'salesUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'salesUnit') ?? ''),
  },
  {
    title: pi.label('quotationQuantity'),
    dataIndex: 'quotationQuantity',
    key: 'quotationQuantity',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'quotationQuantity') ?? ''),
  },
  {
    title: pi.label('salesPerUnit'),
    dataIndex: 'salesPerUnit',
    key: 'salesPerUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'salesPerUnit') ?? ''),
  },
  {
    title: pi.label('quotationUnitPrice'),
    dataIndex: 'quotationUnitPrice',
    key: 'quotationUnitPrice',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'quotationUnitPrice') ?? ''),
  },
  {
    title: pi.label('quotationUnitPriceMoving'),
    dataIndex: 'quotationUnitPriceMoving',
    key: 'quotationUnitPriceMoving',
    width: 130,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'quotationUnitPriceMoving') ?? ''),
  },
  {
    title: pi.label('quotationUnitPriceStandard'),
    dataIndex: 'quotationUnitPriceStandard',
    key: 'quotationUnitPriceStandard',
    width: 130,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'quotationUnitPriceStandard') ?? ''),
  },
  {
    title: pi.label('quotationUnitPricePurchase'),
    dataIndex: 'quotationUnitPricePurchase',
    key: 'quotationUnitPricePurchase',
    width: 130,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'quotationUnitPricePurchase') ?? ''),
  },
  {
    title: pi.label('stdMinutes'),
    dataIndex: 'stdMinutes',
    key: 'stdMinutes',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'stdMinutes') ?? ''),
  },
  {
    title: pi.label('stdShorts'),
    dataIndex: 'stdShorts',
    key: 'stdShorts',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'stdShorts') ?? ''),
  },
  {
    title: pi.label('materialCostMoving'),
    dataIndex: 'materialCostMoving',
    key: 'materialCostMoving',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'materialCostMoving') ?? ''),
  },
  {
    title: pi.label('materialCostStandard'),
    dataIndex: 'materialCostStandard',
    key: 'materialCostStandard',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'materialCostStandard') ?? ''),
  },
  {
    title: pi.label('materialCostPurchase'),
    dataIndex: 'materialCostPurchase',
    key: 'materialCostPurchase',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'materialCostPurchase') ?? ''),
  },
  {
    title: pi.label('laborCost'),
    dataIndex: 'laborCost',
    key: 'laborCost',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'laborCost') ?? ''),
  },
  {
    title: pi.label('manufacturingCost'),
    dataIndex: 'manufacturingCost',
    key: 'manufacturingCost',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'manufacturingCost') ?? ''),
  },
  {
    title: pi.label('packagingCost'),
    dataIndex: 'packagingCost',
    key: 'packagingCost',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'packagingCost') ?? ''),
  },
  {
    title: pi.label('transportationCost'),
    dataIndex: 'transportationCost',
    key: 'transportationCost',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'transportationCost') ?? ''),
  },
  {
    title: pi.label('customsCost'),
    dataIndex: 'customsCost',
    key: 'customsCost',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'customsCost') ?? ''),
  },
  {
    title: pi.label('moldCost'),
    dataIndex: 'moldCost',
    key: 'moldCost',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'moldCost') ?? ''),
  },
  {
    title: pi.label('developmentCost'),
    dataIndex: 'developmentCost',
    key: 'developmentCost',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'developmentCost') ?? ''),
  },
  {
    title: pi.label('managementCost'),
    dataIndex: 'managementCost',
    key: 'managementCost',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'managementCost') ?? ''),
  },
  {
    title: pi.label('riskCost'),
    dataIndex: 'riskCost',
    key: 'riskCost',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'riskCost') ?? ''),
  },
  {
    title: pi.label('unitCostMoving'),
    dataIndex: 'unitCostMoving',
    key: 'unitCostMoving',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'unitCostMoving') ?? ''),
  },
  {
    title: pi.label('unitCostStandard'),
    dataIndex: 'unitCostStandard',
    key: 'unitCostStandard',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'unitCostStandard') ?? ''),
  },
  {
    title: pi.label('unitCostPurchase'),
    dataIndex: 'unitCostPurchase',
    key: 'unitCostPurchase',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'unitCostPurchase') ?? ''),
  },
  {
    title: pi.label('profitRate'),
    dataIndex: 'profitRate',
    key: 'profitRate',
    width: 100,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'profitRate') ?? ''),
  },
  {
    title: pi.label('profitAmountMoving'),
    dataIndex: 'profitAmountMoving',
    key: 'profitAmountMoving',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'profitAmountMoving') ?? ''),
  },
  {
    title: pi.label('profitAmountStandard'),
    dataIndex: 'profitAmountStandard',
    key: 'profitAmountStandard',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'profitAmountStandard') ?? ''),
  },
  {
    title: pi.label('profitAmountPurchase'),
    dataIndex: 'profitAmountPurchase',
    key: 'profitAmountPurchase',
    width: 110,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'profitAmountPurchase') ?? ''),
  },
  {
    title: pi.label('suggestedUnitPriceMoving'),
    dataIndex: 'suggestedUnitPriceMoving',
    key: 'suggestedUnitPriceMoving',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'suggestedUnitPriceMoving') ?? ''),
  },
  {
    title: pi.label('suggestedUnitPriceStandard'),
    dataIndex: 'suggestedUnitPriceStandard',
    key: 'suggestedUnitPriceStandard',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'suggestedUnitPriceStandard') ?? ''),
  },
  {
    title: pi.label('suggestedUnitPricePurchase'),
    dataIndex: 'suggestedUnitPricePurchase',
    key: 'suggestedUnitPricePurchase',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'suggestedUnitPricePurchase') ?? ''),
  },
  {
    title: pi.label('costingDate'),
    dataIndex: 'costingDate',
    key: 'costingDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'costingDate') ?? ''),
  },
  {
    title: pi.label('discountRate'),
    dataIndex: 'discountRate',
    key: 'discountRate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'discountRate') ?? ''),
  },
  {
    title: pi.label('discountAmount'),
    dataIndex: 'discountAmount',
    key: 'discountAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'discountAmount') ?? ''),
  },
  {
    title: pi.label('taxCode'),
    dataIndex: 'taxCode',
    key: 'taxCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'taxCode') ?? ''),
  },
  {
    title: pi.label('taxIncludedAmount'),
    dataIndex: 'taxIncludedAmount',
    key: 'taxIncludedAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'taxIncludedAmount') ?? ''),
  },
  {
    title: pi.label('untaxedAmount'),
    dataIndex: 'untaxedAmount',
    key: 'untaxedAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'untaxedAmount') ?? ''),
  },
  {
    title: pi.label('taxAmount'),
    dataIndex: 'taxAmount',
    key: 'taxAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'taxAmount') ?? ''),
  },
  {
    title: pi.label('quotationAmountMoving'),
    dataIndex: 'quotationAmountMoving',
    key: 'quotationAmountMoving',
    width: 130,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'quotationAmountMoving') ?? ''),
  },
  {
    title: pi.label('quotationAmountStandard'),
    dataIndex: 'quotationAmountStandard',
    key: 'quotationAmountStandard',
    width: 130,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'quotationAmountStandard') ?? ''),
  },
  {
    title: pi.label('quotationAmountPurchase'),
    dataIndex: 'quotationAmountPurchase',
    key: 'quotationAmountPurchase',
    width: 130,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'quotationAmountPurchase') ?? ''),
  },
  {
    title: pi.label('pricingDate'),
    dataIndex: 'pricingDate',
    key: 'pricingDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'pricingDate') ?? ''),
  },
  {
    title: pi.label('grossWeight'),
    dataIndex: 'grossWeight',
    key: 'grossWeight',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'grossWeight') ?? ''),
  },
  {
    title: pi.label('netWeight'),
    dataIndex: 'netWeight',
    key: 'netWeight',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'netWeight') ?? ''),
  },
  {
    title: pi.label('weightUnit'),
    dataIndex: 'weightUnit',
    key: 'weightUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'weightUnit') ?? ''),
  },
  {
    title: pi.label('volume'),
    dataIndex: 'volume',
    key: 'volume',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'volume') ?? ''),
  },
  {
    title: pi.label('volumeUnit'),
    dataIndex: 'volumeUnit',
    key: 'volumeUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'volumeUnit') ?? ''),
  },
  {
    title: pi.label('profitCenterCode'),
    dataIndex: 'profitCenterCode',
    key: 'profitCenterCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'profitCenterCode') ?? ''),
  },
  {
    title: pi.label('isObsolete'),
    dataIndex: 'isObsolete',
    key: 'isObsolete',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SalesQuotationProduct }) =>
      String(getSalesQuotationProductField(record, 'isObsolete') ?? ''),
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:sales:quotation:update',
        onClick: (record: SalesQuotationProduct) => void handleEdit(record),
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:sales:quotation:delete',
        onClick: (record: SalesQuotationProduct) => void handleDeleteOne(record),
      },
    ],
  }),
])

/** 与 TaktSingleTable 展示列对齐（用于汇总行单元格） */
const resolvedSummaryColumns = computed(() => {
  const userCols = normalizeUserTableColumns(columns.value)
  const merged = mergeDefaultColumns(userCols, t, true, 'company')
  const keys = visibleColumnKeys.value
  if (keys.length > 0) {
    return filterTableColumnsByVisibleKeys(merged, keys, merged)
  }
  return filterMergedColumnsByDefaultVisible(merged, userCols, {
    idColumnKey: 'salesQuotationProductId',
    actionColumnKey: 'action',
    tableMode: 'masterDetailDetail',
    entityScope: 'company',
  })
})

const summarySumFieldSet = new Set<string>(SALESQUOTATIONPRODUCT_SUMMARY_SUM_FIELDS)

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
    SALESQUOTATIONPRODUCT_SUMMARY_SUM_FIELDS.map((field) => [field, 0]),
  ) as Record<(typeof SALESQUOTATIONPRODUCT_SUMMARY_SUM_FIELDS)[number], number>
  for (const row of dataSource.value) {
    for (const field of SALESQUOTATIONPRODUCT_SUMMARY_SUM_FIELDS) {
      const num = Number(getSalesQuotationProductField(row, field))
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
  onChange: (keys: (string | number)[], rows: SalesQuotationProduct[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    const row = rows.length === 1 ? (rows[0] ?? null) : null
    selecmedRow.value = row
    if (row) {
      void loadProductAssociations(row)
    }
  },
  onSelect: (record: SalesQuotationProduct, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
      void loadProductAssociations(record)
    } else if (selecmedRow.value && getSalesQuotationProductId(selecmedRow.value) === getSalesQuotationProductId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: SalesQuotationProduct[]) => {
    const row = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
    selecmedRow.value = row
    if (row) {
      void loadProductAssociations(row)
    }
  },
}))

/**
 * 行点击选中成品并加载 Product→关联从表
 * @param record 行数据
 */
function onClickRow(record: SalesQuotationProduct) {
  const key = getSalesQuotationProductId(record)
  return {
    onClick: () => {
      selecmedRowKeys.value = [key]
      selecmedRows.value = [record]
      selecmedRow.value = record
      void loadProductAssociations(record)
    },
    class: selecmedRowKeys.value.includes(key)
      ? 'takt-header-line-table-row-selecmed cursor-pointer'
      : 'cursor-pointer',
  }
}

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {SalesQuotationProductQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<SalesQuotationProductQuery>): SalesQuotationProductQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: SalesQuotationProductQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    salesQuotationHeaderId: masterSalesQuotationId.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof SalesQuotationProductQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of SALESQUOTATIONPRODUCT_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    query.lineNumber = form.lineNumber
  }
  if (form.quotationQuantity !== undefined && form.quotationQuantity !== null) {
    query.quotationQuantity = form.quotationQuantity
  }
  if (form.salesPerUnit !== undefined && form.salesPerUnit !== null) {
    query.salesPerUnit = form.salesPerUnit
  }
  if (form.quotationUnitPrice !== undefined && form.quotationUnitPrice !== null) {
    query.quotationUnitPrice = form.quotationUnitPrice
  }
  if (form.discountRate !== undefined && form.discountRate !== null) {
    query.discountRate = form.discountRate
  }
  if (form.discountAmount !== undefined && form.discountAmount !== null) {
    query.discountAmount = form.discountAmount
  }
  if (form.taxIncludedAmount !== undefined && form.taxIncludedAmount !== null) {
    query.taxIncludedAmount = form.taxIncludedAmount
  }
  if (form.untaxedAmount !== undefined && form.untaxedAmount !== null) {
    query.untaxedAmount = form.untaxedAmount
  }
  if (form.taxAmount !== undefined && form.taxAmount !== null) {
    query.taxAmount = form.taxAmount
  }
  if (form.quotationAmountMoving !== undefined && form.quotationAmountMoving !== null) {
    query.quotationAmountMoving = form.quotationAmountMoving
  }
  if (form.quotationAmountStandard !== undefined && form.quotationAmountStandard !== null) {
    query.quotationAmountStandard = form.quotationAmountStandard
  }
  if (form.quotationAmountPurchase !== undefined && form.quotationAmountPurchase !== null) {
    query.quotationAmountPurchase = form.quotationAmountPurchase
  }
  if (form.grossWeight !== undefined && form.grossWeight !== null) {
    query.grossWeight = form.grossWeight
  }
  if (form.netWeight !== undefined && form.netWeight !== null) {
    query.netWeight = form.netWeight
  }
  if (form.volume !== undefined && form.volume !== null) {
    query.volume = form.volume
  }
  if (form.isObsolete !== undefined && form.isObsolete !== null) {
    query.isObsolete = form.isObsolete
  }
  return query
}

/** 清空 Product 关联缓存（Component/Operation/Mold） */
function clearExpandedComponentCaches(): void {
  Object.keys(expandedComponentMap).forEach((k) => {
    delete expandedComponentMap[k]
  })
  Object.keys(expandedOperationMap).forEach((k) => {
    delete expandedOperationMap[k]
  })
  Object.keys(expandedMoldDraftMap).forEach((k) => {
    delete expandedMoldDraftMap[k]
  })
  Object.keys(expandedDetailLoadingMap).forEach((k) => {
    delete expandedDetailLoadingMap[k]
  })
  Object.keys(profitRateDraftMap).forEach((k) => {
    delete profitRateDraftMap[k]
  })
  Object.keys(profitRateSavingMap).forEach((k) => {
    delete profitRateSavingMap[k]
  })
  Object.keys(moldSavingMap).forEach((k) => {
    delete moldSavingMap[k]
  })
}

async function loadData() {
  if (!hasMasterSelection.value) {
    dataSource.value = []
    total.value = 0
    selecmedRowKeys.value = []
    selecmedRows.value = []
    selecmedRow.value = null
    clearExpandedComponentCaches()
    return
  }
  loading.value = true
  try {
    const res = await getSalesQuotationProductList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
    clearExpandedComponentCaches()
    const keepId = selecmedRow.value ? getSalesQuotationProductId(selecmedRow.value) : ''
    const refreshed =
      (keepId
        ? dataSource.value.find((row) => getSalesQuotationProductId(row) === keepId)
        : undefined)
      ?? dataSource.value[0]
      ?? null
    selecmedRow.value = refreshed
    if (refreshed) {
      const id = getSalesQuotationProductId(refreshed)
      selecmedRows.value = [refreshed]
      selecmedRowKeys.value = [id]
      await loadProductAssociations(refreshed, true)
    } else {
      selecmedRows.value = []
      selecmedRowKeys.value = []
    }
  } catch (error: unknown) {
    const err = error as { message?: string }
    message.error(err?.message || t('common.feedback.load.data.failed'))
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
watch(masterSalesQuotationId, () => {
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

async function handleEdit(record: SalesQuotationProduct) {
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await getSalesQuotationProductById(getSalesQuotationProductId(record))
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
    const id = formData.value?.salesQuotationProductId
    if (id) {
      await updateSalesQuotationProduct(id, payload)
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createSalesQuotationProduct(payload)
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

async function handleDeleteOne(record: SalesQuotationProduct) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', {
      entity: pi.self(),
      name: t('common.tip.this.target', { target: pi.self() }),
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      await deleteSalesQuotationProductById(getSalesQuotationProductId(record))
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
      const ids = selecmedRows.value.map((r) => getSalesQuotationProductId(r)).filter(Boolean)
      await deleteSalesQuotationProductBatch(ids)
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
  const res = await getSalesQuotationProductTemplate(sheetName, fileName)
  return (res as any)?.data ?? res
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importSalesQuotationProduct(file, sheetName)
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
    const exportMeta = await exportSalesQuotationProduct(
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
    const err = error as { message?: string }
    message.error(err?.message || t('common.feedback.export.failed', { target: pi.self() }))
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

<style scoped>
/* a-spin / a-tabs 嵌套需占满关联区剩余高度，避免只看到 Product */
.quotation-item-panel__assoc :deep(.ant-spin-nested-loading),
.quotation-item-panel__assoc :deep(.ant-spin-container) {
  display: flex;
  flex: 1 1 auto;
  flex-direction: column;
  min-height: 0;
  height: 100%;
}
.quotation-item-panel__assoc-tabs {
  display: flex;
  flex: 1 1 auto;
  flex-direction: column;
  min-height: 0;
}
.quotation-item-panel__assoc-tabs :deep(.ant-tabs-nav) {
  margin-bottom: 8px;
  flex-shrink: 0;
}
.quotation-item-panel__assoc-tabs :deep(.ant-tabs-content-holder) {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}
.quotation-item-panel__assoc-tabs :deep(.ant-tabs-content),
.quotation-item-panel__assoc-tabs :deep(.ant-tabs-tabpane) {
  height: 100%;
}
</style>
