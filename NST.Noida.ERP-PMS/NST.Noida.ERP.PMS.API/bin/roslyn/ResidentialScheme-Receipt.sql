;with cte_Property as(
select am.RID as RID,
am.AllotmentDate as AllotmentDate,
am.PropertyId,
spt.SectorId,
sm.SectorName as SectorName,
spt.BlockId,
bm.BlockName as BlockName,
spt.PropertyNo as PlotNo,
spt.TotalArea as TotalArea,
(ad.tFirstName + ' ' + ISNULL(ad.tMiddleName,'') + ' ' + ISNULL(ad.tLastName,'')) as Allottee
from [NoidaMigration].[dbo].AllotmentMaster am
join [NoidaMigration].[dbo].ApplicationDetails ad on am.Rid=ad.registrationId
left outer join [NoidaMigration].[dbo].SchemePropTrans spt on am.PropertyId=spt.PropertyId
left outer join [NoidaMigration].[dbo].SectorMst sm on spt.SectorId=sm.SectorId
left outer join [NoidaMigration].[dbo].BlockMst bm on spt.BlockId=bm.blockid
where am.IsActive=1 and spt.DepartmentId=3 and spt.schemeId=222222 and spt.IsActive=1
)
--cte_registration_money as(
--select 
--ri.regId as RID,
--rsh.ReceiptSubHeadId,
--rsh.ReceiptSubHead,
--rid.TaxableAmount as EMD
--from FMS.ReceiptIncome ri
--join FMS.ReceiptIncomeDetails rid on ri.ReceiptIncomeId=rid.ReceiptIncomeId
--join FMS.ChallanMaster cm on ri.ChallanNo=cm.Challan_Id
--join FMS.ReceiptSubHeadMst rsh on rid.ReceiptSubHeadId=rsh.ReceiptSubHeadId
--join cte_Property ctep on ctep.rid=ri.RegId
--where ri.CanEditReceipt=1 and rsh.IsActive=1 --and rid.IsActive=1 
--and rid.ReceiptSubheadId in (128,185)
--),
--cte_allotment_money as(
--select 
--ri.regId as RID,
--rsh.ReceiptSubHeadId,
--rsh.ReceiptSubHead,
--rid.TaxableAmount as AllotmentMoney
--from FMS.ReceiptIncome ri
--join FMS.ReceiptIncomeDetails rid on ri.ReceiptIncomeId=rid.ReceiptIncomeId
--join FMS.ChallanMaster cm on ri.ChallanNo=cm.Challan_Id
--join FMS.ReceiptSubHeadMst rsh on rid.ReceiptSubHeadId=rsh.ReceiptSubHeadId
--right outer join cte_Property ctep on ctep.rid=ri.RegId
--where ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1 
--and ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1
--and rid.ReceiptSubheadId=2
--),
--cte_balance_allotment_money as(
--select 
--ri.regId as RID,
--rsh.ReceiptSubHeadId,
--rsh.ReceiptSubHead,
--rid.TaxableAmount as BalanceAllotmentMoney
--from FMS.ReceiptIncome ri
--join FMS.ReceiptIncomeDetails rid on ri.ReceiptIncomeId=rid.ReceiptIncomeId
--join FMS.ChallanMaster cm on ri.ChallanNo=cm.Challan_Id
--join FMS.ReceiptSubHeadMst rsh on rid.ReceiptSubHeadId=rsh.ReceiptSubHeadId
--right outer join cte_Property ctep on ctep.rid=ri.RegId
--where ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1 
--and ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1
--and rid.ReceiptSubheadId=285
--),
--cte_allotment_money_interest as(
--select 
--ri.regId as RID,
--rsh.ReceiptSubHeadId,
--rsh.ReceiptSubHead,
--rid.TaxableAmount as AllotmentMoneyInterest
--from FMS.ReceiptIncome ri
--join FMS.ReceiptIncomeDetails rid on ri.ReceiptIncomeId=rid.ReceiptIncomeId
--join FMS.ChallanMaster cm on ri.ChallanNo=cm.Challan_Id
--join FMS.ReceiptSubHeadMst rsh on rid.ReceiptSubHeadId=rsh.ReceiptSubHeadId
--join cte_Property ctep on ctep.rid=ri.RegId
--where ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1 
--and ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1
--and rid.ReceiptSubheadId=162
--),
--cte_full_installment as(
--select 
--ri.regId as RID,
--rsh.ReceiptSubHeadId,
--rsh.ReceiptSubHead,
--rid.TaxableAmount as OneTimeInstallment
--from FMS.ReceiptIncome ri
--join FMS.ReceiptIncomeDetails rid on ri.ReceiptIncomeId=rid.ReceiptIncomeId
--join FMS.ChallanMaster cm on ri.ChallanNo=cm.Challan_Id
--join FMS.ReceiptSubHeadMst rsh on rid.ReceiptSubHeadId=rsh.ReceiptSubHeadId
--join cte_Property ctep on ctep.rid=ri.RegId
--where ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1 
--and ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1
--and rid.ReceiptSubheadId=191
--),
--cte_full_installment_interest as(
--select 
--ri.regId as RID,
--rsh.ReceiptSubHeadId,
--rsh.ReceiptSubHead,
--rid.TaxableAmount as OneTimeInstallmentInterest
--from FMS.ReceiptIncome ri
--join FMS.ReceiptIncomeDetails rid on ri.ReceiptIncomeId=rid.ReceiptIncomeId
--join FMS.ChallanMaster cm on ri.ChallanNo=cm.Challan_Id
--join FMS.ReceiptSubHeadMst rsh on rid.ReceiptSubHeadId=rsh.ReceiptSubHeadId
--join cte_Property ctep on ctep.rid=ri.RegId
--where ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1 
--and ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1
--and rid.ReceiptSubheadId=192
--),
--cte_onetime_leaserent as(
--select 
--ri.regId as RID,
--rsh.ReceiptSubHeadId,
--rsh.ReceiptSubHead,
--rid.TaxableAmount as OneTimeLeaserent
--from FMS.ReceiptIncome ri
--join FMS.ReceiptIncomeDetails rid on ri.ReceiptIncomeId=rid.ReceiptIncomeId
--join FMS.ChallanMaster cm on ri.ChallanNo=cm.Challan_Id
--join FMS.ReceiptSubHeadMst rsh on rid.ReceiptSubHeadId=rsh.ReceiptSubHeadId
--join cte_Property ctep on ctep.rid=ri.RegId
--where ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1 
--and ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1
--and rid.ReceiptSubheadId=97
--),
--cte_leaserent as(
--select 
--ri.regId as RID,
--rsh.ReceiptSubHeadId,
--rsh.ReceiptSubHead,
--rid.TaxableAmount as LeaseRent
--from FMS.ReceiptIncome ri
--join FMS.ReceiptIncomeDetails rid on ri.ReceiptIncomeId=rid.ReceiptIncomeId
--join FMS.ChallanMaster cm on ri.ChallanNo=cm.Challan_Id
--join FMS.ReceiptSubHeadMst rsh on rid.ReceiptSubHeadId=rsh.ReceiptSubHeadId
--join cte_Property ctep on ctep.rid=ri.RegId
--where ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1 
--and ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1
--and rid.ReceiptSubheadId=4
--),
--cte_Installment as(
--select 
--ri.regId as RID,
--rsh.ReceiptSubHeadId,
--rsh.ReceiptSubHead,
--rid.TaxableAmount as Installment
--from FMS.ReceiptIncome ri
--join FMS.ReceiptIncomeDetails rid on ri.ReceiptIncomeId=rid.ReceiptIncomeId
--join FMS.ChallanMaster cm on ri.ChallanNo=cm.Challan_Id
--join FMS.ReceiptSubHeadMst rsh on rid.ReceiptSubHeadId=rsh.ReceiptSubHeadId
--join cte_Property ctep on ctep.rid=ri.RegId
--where ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1 
--and ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1
--and rid.ReceiptSubheadId=1
--),
--cte_Installment_interest as(
--select 
--ri.regId as RID,
--rsh.ReceiptSubHeadId,
--rsh.ReceiptSubHead,
--rid.TaxableAmount as InstallmentInterest
--from FMS.ReceiptIncome ri
--join FMS.ReceiptIncomeDetails rid on ri.ReceiptIncomeId=rid.ReceiptIncomeId
--join FMS.ChallanMaster cm on ri.ChallanNo=cm.Challan_Id
--join FMS.ReceiptSubHeadMst rsh on rid.ReceiptSubHeadId=rsh.ReceiptSubHeadId
--join cte_Property ctep on ctep.rid=ri.RegId
--where ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1 
--and ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1
--and rid.ReceiptSubheadId=7
--),
--,cte_other_deposit as(
--select 
--ri.regId as RID,
--rsh.ReceiptSubHeadId,
--rsh.ReceiptSubHead,
--sum(rid.TaxableAmount) as Other
--from FMS.ReceiptIncome ri
--join FMS.ReceiptIncomeDetails rid on ri.ReceiptIncomeId=rid.ReceiptIncomeId
--join FMS.ChallanMaster cm on ri.ChallanNo=cm.Challan_Id
--join FMS.ReceiptSubHeadMst rsh on rid.ReceiptSubHeadId=rsh.ReceiptSubHeadId
--join cte_Property ctep on ctep.rid=ri.RegId
--where ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1 
--and ri.CanEditReceipt=1 and rsh.IsActive=1 and rid.IsActive=1
--and rid.ReceiptSubheadId in (99,8,40,6,3,632,38,11)
--group by ri.RegId,rsh.ReceiptSubHeadId,rsh.ReceiptSubHead
--)

select 
ctep.RID,
ctep.AllotmentDate,
ctep.SectorName,
ctep.BlockName,
ctep.PlotNo,
ctep.TotalArea,
ctep.Allottee,
(select sum(rid.TaxableAmount) from  FMS.ReceiptIncome ri join FMS.ReceiptIncomeDetails rid on ri.ReceiptIncomeId=rid.ReceiptIncomeId where ri.regId=ctep.RID and rid.ReceiptSubHeadId in (128,185)) as EMD,
(select sum(rid2.TaxableAmount) from  FMS.ReceiptIncome ri2 join FMS.ReceiptIncomeDetails rid2 on ri2.ReceiptIncomeId=rid2.ReceiptIncomeId where ri2.regId=ctep.RID and rid2.ReceiptSubHeadId=2) as AllotmentMoney,
(select sum(rid3.TaxableAmount) from  FMS.ReceiptIncome ri3 join FMS.ReceiptIncomeDetails rid3 on ri3.ReceiptIncomeId=rid3.ReceiptIncomeId where ri3.regId=ctep.RID and rid3.ReceiptSubHeadId=285) as BalanceAllotmentMoney,
(select sum(rid4.TaxableAmount) from  FMS.ReceiptIncome ri4 join FMS.ReceiptIncomeDetails rid4 on ri4.ReceiptIncomeId=rid4.ReceiptIncomeId where ri4.regId=ctep.RID and rid4.ReceiptSubHeadId=162) as AllotmentMoneyInterest,
(select sum(rid5.TaxableAmount) from  FMS.ReceiptIncome ri5 join FMS.ReceiptIncomeDetails rid5 on ri5.ReceiptIncomeId=rid5.ReceiptIncomeId where ri5.regId=ctep.RID and rid5.ReceiptSubHeadId=191) as OneTimeFullInstallment,
(select sum(rid6.TaxableAmount) from  FMS.ReceiptIncome ri6 join FMS.ReceiptIncomeDetails rid6 on ri6.ReceiptIncomeId=rid6.ReceiptIncomeId where ri6.regId=ctep.RID and rid6.ReceiptSubHeadId=192) as InterestOnFullInstallment,
(select sum(rid7.TaxableAmount) from  FMS.ReceiptIncome ri7 join FMS.ReceiptIncomeDetails rid7 on ri7.ReceiptIncomeId=rid7.ReceiptIncomeId where ri7.regId=ctep.RID and rid7.ReceiptSubHeadId=97) as OneTimeLeaseRent,
(select sum(rid8.TaxableAmount) from  FMS.ReceiptIncome ri8 join FMS.ReceiptIncomeDetails rid8 on ri8.ReceiptIncomeId=rid8.ReceiptIncomeId where ri8.regId=ctep.RID and rid8.ReceiptSubHeadId=1) as Installment,
(select sum(rid9.TaxableAmount) from  FMS.ReceiptIncome ri9 join FMS.ReceiptIncomeDetails rid9 on ri9.ReceiptIncomeId=rid9.ReceiptIncomeId where ri9.regId=ctep.RID and rid9.ReceiptSubHeadId=7) as InstallmentInterest,
0 as Other
from  cte_Property ctep 

--where ri.CanEditReceipt=1
--and ri.DepositeDate >= '2024-06-07' and ri.DepositeDate<='2024-08-07'
--order by ri.sectorname, ri.blockname
