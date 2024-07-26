

 if not exists(select * from tbllabeldetailformwise where code='Add' and formid='activityitems')
 insert into tbllabeldetailformwise (Code,formid) values ('Add','activityitems')

 if not exists(select * from tbllabeldetailformwise where code='Edit' and formid='activityitems')
 insert into tbllabeldetailformwise (Code,formid) values ('Edit','activityitems')

  if not exists(select * from tbllabeldetailformwise where code='Delete' and formid='activityitems')
 insert into tbllabeldetailformwise (Code,formid) values ('Delete','activityitems')

 if not exists(select * from tbllabeldetailformwise where code='Update' and formid='activityitems')
 insert into tbllabeldetailformwise (Code,formid) values ('Update','activityitems')

 if not exists(select * from tbllabeldetailformwise where code='Cancel' and formid='activityitems')
 insert into tbllabeldetailformwise (Code,formid) values ('Cancel','activityitems')
