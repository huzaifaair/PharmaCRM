IF OBJECT_ID('dbo.SP_DD_GetFormMenuAndRights', 'P') IS NOT NULL
BEGIN
    -- If it exists, drop it
    DROP PROCEDURE dbo.SP_DD_GetFormMenuAndRights
END
GO
Create PROCEDURE [dbo].[SP_DD_GetFormMenuAndRights] 

@FormIdClause nvarchar(max),
@UserId nvarchar(50),
@CCode nvarchar(10),
@ApplicationCode nvarchar(20)
AS

BEGIN
	 BEGIN TRY      

	declare @query nvarchar(max)  ='select Uf.UserId,Uf.Ccode,Uf.FormId,dbo.FN_GetFormModule(Fm.FormId,'''+@ApplicationCode+''') as Module,
	Fm.Description,Fm.ArabicDescription,Uf.AddMode,Uf.EditMode,Uf.DeleteMode,Uf.ViewMode from FormMenuItems Fm inner join UserFormRights Uf
	 on Fm.FormId = Uf.FormID AND Fm.ApplicationCode = UF.ApplicationCode
	where Fm.ApplicationCode='''+ @ApplicationCode +''' and Fm.IsRoot = 0 and Fm.IsParent = 0 and Fm.active = 1 
	and Uf.UserId ='+@UserId+' and Uf.Ccode =' +@CCode+' and '


	set @query = @query + @FormIdClause;
	--print @query
	exec(@query)


	end try                                                              
BEGIN CATCH                                                                                    
                                                                      
  print 'Error'                                                                     
                                                                      
print ERROR_NUMBER()                                                                      
                                                                      
print ERROR_SEVERITY()                                                                      
print ERROR_STATE()          
print 'line number'                                       
print ERROR_LINE()         
select ERROR_MESSAGE() +  ERROR_LINE()  + ERROR_NUMBER()    ;                                                        
end catch 

End
GO