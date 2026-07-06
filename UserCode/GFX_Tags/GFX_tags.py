import os, sys
from datetime import datetime
# please make sure pandas is installed in python   Install Instruction: pip install pandas --proxy http://proxy-dmz.intel.com:911/
# please make sure Jinja2 is installed in python   Install Instruction: pip install jinja2 --proxy http://proxy-dmz.intel.com:911/
# please make sure openpyxl is installed in python Install Instruction: pip install openpyxl --proxy http://proxy-dmz.intel.com:911/

SKU_TAGS=[]

def _extract_assignment_value(raw_line):
    if '=' not in raw_line:
        return ''

    value = raw_line.split('=', 1)[1]
    # Remove inline comments like: ; # USER TODO: define value
    value = value.split('#', 1)[0]
    value = value.strip().rstrip(';').strip()

    if len(value) >= 2 and ((value[0] == '"' and value[-1] == '"') or (value[0] == "'" and value[-1] == "'")):
        value = value[1:-1]

    return value.strip()

def _extract_csv_assignment_values(raw_line):
    value = _extract_assignment_value(raw_line)
    if not value:
        return []
    return [item.strip() for item in value.split(',') if item.strip()]

def extract_Gfxsb_tags(mname,start,end,content):
    line={'module':'Null','bypass':'0','Instance_name':'Null','Flow':'None','IsUnique':'NULL','Tag':'Null'}
    line['module'] = mname
    for index in range(start,end):
        if content[index].startswith('CSharpTest'):
            Instance_name=content[index].split(' ')[-1].strip()
            line['Instance_name']=Instance_name
            line['Flow']=Instance_name.split('_')[4].strip()

        elif content[index].split('=')[0].strip() == 'Tag':
            tag = _extract_assignment_value(content[index])
            line['Tag'] = tag


            if tag in SKU_TAGS:
                line['IsUnique']='n'
                SKU_TAGS.append(tag)
            else:
                line['IsUnique']=('y')
                SKU_TAGS.append(tag)

        elif 'TestPlan' in content[index]:
            module=content[index]
            line['module']=module

        elif content[index].split('=')[0].strip() == 'BypassPort':
            bypass = _extract_assignment_value(content[index])
            line['bypass']=bypass

    return list(line.values())
    # else:
    #     return []

def extract_UserDefinition_tag(mname,start,end,content):
    line = {'module':'Null','bypass':'0','Instance_name':'Null','Flow':'None','IsUnique':'NULL','Tag':'Null'}
    line['module'] = mname
    for index in range(start,end):
        if content[index].startswith('CSharpTest'):
            Instance_name=content[index].split(' ')[-1].strip()
            line['Instance_name']=Instance_name
            line['Flow']=Instance_name.split('_')[4].strip()

        elif content[index].split('=')[0].strip() == 'Tag':
            tag = _extract_assignment_value(content[index])
            line['Tag'] = tag

            if tag in SKU_TAGS:
                line['IsUnique']='n'
                SKU_TAGS.append(tag)
            else:
                line['IsUnique']=('y')
                SKU_TAGS.append(tag)

        elif content[index].split('=')[0].strip() == 'BypassPort':
            bypass = _extract_assignment_value(content[index])
            line['bypass']=bypass

    # if line['Flow'] != 'DEDC' and line['Flow'] != 'None':
    return list(line.values())
    # else:
    #     return []


def exetract_AggEval_tags(mname,start,end,content):
    line={'agg_testname':None,'Flow':'None','evaluate_tags':[],'tag_to_write':None}
    for index in range(start, end):
        if content[index].startswith('CSharpTest'):
            Instance_name=content[index].split(' ')[-1].strip()
            line['agg_testname']=Instance_name
            # print(Instance_name)
            line['Flow']=Instance_name.split('_')[4].strip()

        elif content[index].split('=')[0].strip() == 'RequiredTagsForEvaluation':
            evaluate_tag = _extract_csv_assignment_values(content[index])
            line['evaluate_tags'] = line['evaluate_tags'] + evaluate_tag
            # print(evaluate_tag)

        elif content[index].split('=')[0].strip() == 'OptionalTagsForEvaluation':
            evaluate_tag = _extract_csv_assignment_values(content[index])
            line['evaluate_tags'] = line['evaluate_tags'] + evaluate_tag
            # print(evaluate_tag)

        elif content[index].split('=')[0].strip() == 'Tag':
            tag_to_write = _extract_assignment_value(content[index])
            line['tag_to_write']=tag_to_write
            # print(tag_to_write)

    return list(line.values())

def Gfxsb_UserDefinition_AggEval_start_end(content):

    Gfxsb_content=[]
    AggEval_content=[]
    UserDefinition_content=[]

    for index,line in enumerate(content):
        if 'TestPlan' in line:
            TestPlan=line.split(' ')[1].strip()[:-1]
        if ('CSharpTest PrimeGfxScoreBoardTestMethod' in line
                or 'CSharpTest PrimeGfxMbistHryToTagTestMethod' in line
                or 'CSharpTest PrimeGfxSsnScoreBoardTestMethod' in line):
            start=end=index
            while '}' not in content[end]:
                end+=1
            Gfxsb_content.append((TestPlan,start-1,end))

        elif 'CSharpTest PrimeGfxAddTagByUserDefinitionTestMethod' in line:
            start=end=index
            while '}' not in content[end]:
                end+=1
            UserDefinition_content.append((TestPlan,start-1,end))

        elif 'CSharpTest PrimeGfxEvaluateTestMethod' in line:
            start=end=index
            while '}' not in content[end]:
                end+=1
            AggEval_content.append((TestPlan,start-1,end))
                

    return Gfxsb_content,AggEval_content,UserDefinition_content

def TPI_AggEval_start_end(content):

    TPI_Agg_Content=[]

    for index,line in enumerate(content):
        if 'TestPlan' in line:
            TestPlan=line.split(' ')[1].strip()[:-1]
        if 'CSharpTest PrimeGfxEvaluateTestMethod' in line:
            start=end=index
            while '}' not in content[end]:
                end+=1
            TPI_Agg_Content.append((TestPlan,start-1,end))

    return TPI_Agg_Content

def exetract_TPI_AggEval_tags(mname,start,end,content):
    line={'agg_testname':None,'Flow':'None','evaluate_tags':[],'tag_to_write':None}
    for index in range(start, end):
        if content[index].startswith('CSharpTest'):
            Instance_name=content[index].split(' ')[-1].strip()
            line['agg_testname']=Instance_name
            # print(Instance_name)
            line['Flow']=Instance_name.split('_')[4].strip()

        elif content[index].split('=')[0].strip() == 'RequiredTagsForEvaluation':
            evaluate_tag = _extract_csv_assignment_values(content[index])
            line['evaluate_tags'] = line['evaluate_tags'] + evaluate_tag

        elif content[index].split('=')[0].strip() == 'OptionalTagsForEvaluation':
            evaluate_tag = _extract_csv_assignment_values(content[index])
            line['evaluate_tags'] = line['evaluate_tags'] + evaluate_tag

        elif content[index].split('=')[0].strip() == 'Tag':
            line['tag_to_write'] = _extract_assignment_value(content[index])

    return list(line.values())

def resolve_duplicated_agg(str,res):

    ans_list = str.split(',')
    ans_list.pop(-1)

    if len(ans_list)<=6:
        str_ans=','.join(ans_list).strip()
        res.append(str_ans)
    else:
        right=6
        while right<=len(ans_list)-1:
            basic = ','.join(ans_list[:6])
            basic+=','+ans_list[right]+','+ans_list[right+1]+','+ans_list[right+2]
            str_ans = basic.strip()
            if str_ans[-1]==',':
                str_ans = str_ans[:-1]

            res.append(str_ans)
            right+=3

def UserDefinition_Agg_tag(UserDefinition_content,AggEval_content,TPI_Agg_content,content,soc_content):


    # with open('output.csv','a') as output:
        UserDefinition_tag_line=[]
        for mname, start,end in UserDefinition_content:
            UserDefinition_line = extract_UserDefinition_tag(mname,start,end,content)

            if UserDefinition_line!=[]:
                str_ans=''
                for item in UserDefinition_line:
                    str_ans+=item+','

                for mname, start,end in AggEval_content:
                    Gfx_agg_line = exetract_AggEval_tags(mname,start,end,content)
                    # print(UserDefinition_line[3],Gfx_agg_line[2])
                    if UserDefinition_line[-1] in Gfx_agg_line[2] and UserDefinition_line[3]==Gfx_agg_line[1]:

                        str_ans+=str(Gfx_agg_line[0]).strip()+','+str(Gfx_agg_line[3]).strip()
                        str_ans_len = len(str_ans)
                        for mname,start,end in TPI_Agg_content:
                            Soc_Agg_line=exetract_TPI_AggEval_tags(mname,start,end,soc_content)

                            if Gfx_agg_line[3] in Soc_Agg_line[2] and Gfx_agg_line[1]==Soc_Agg_line[1]:
                                str_ans +=','+str(Soc_Agg_line[3]).strip()+','

                        if str_ans_len == len(str_ans):
                            str_ans += ',' + ' ' + ','

                resolve_duplicated_agg(str_ans, UserDefinition_tag_line)
        return UserDefinition_tag_line
                # output.write(str_ans+'\n')

def Gfxsb_Agg_tag(Gfxsb_content,AggEval_content,TPI_Agg_content,content,soc_content):

    # with open('output.csv','a') as output:
        Gfx_sb_tag_line=[]
        for mname, start,end in Gfxsb_content:
            Gfxsb_line = extract_Gfxsb_tags(mname,start,end,content)
            str_ans=''
            for item in Gfxsb_line:
                str_ans+=item+','

            for mname,start,end in AggEval_content:
                Gfx_agg_line = exetract_AggEval_tags(mname,start,end,content)
                # print(Gfxsb_line[3],Gfx_agg_line[2])
                if Gfxsb_line[-1] in Gfx_agg_line[2] and Gfxsb_line[3]==Gfx_agg_line[1]:
                    str_ans+=str(Gfx_agg_line[0])+','+str(Gfx_agg_line[3])
                    str_ans_len=len(str_ans)
                    for index,(mname,start,end) in enumerate(TPI_Agg_content):
                        Soc_Agg_line=exetract_TPI_AggEval_tags(mname,start,end,soc_content)

                        if Gfx_agg_line[3] in Soc_Agg_line[2] and Gfx_agg_line[1]==Soc_Agg_line[1]:
                            str_ans +=','+str(Soc_Agg_line[3])+','

                    if str_ans_len == len(str_ans):
                        str_ans += ',' + ' ' + ','
            resolve_duplicated_agg(str_ans, Gfx_sb_tag_line)

        return Gfx_sb_tag_line
            # output.write(str_ans+'\n')

def Output_to_csv(Tag_lines, output_dir, ignore_file):
    filename = "GFX_Tags_" + datetime.now().strftime("%Y-%m-%d-%H-%M-%S")
    Sorted_tag_line=sorted(Tag_lines,key= lambda x: not len(x.split(','))<9)
    bypassed=[]
    errors = 0
    output_file = os.path.join(output_dir, filename + ".csv")
    # with open('bypassed.csv','w') as bypassed:
    #     header = 'Instance_name,flow,Is_Unique,Tag,Module,Bypass,Agg_to_Module_Test,Agg_to_module_SKU,AGGregate_toSOC'
    #     bypassed.write(header+'\n')
    ignore_list = Read_ignore_list_file(ignore_file)
    with open(output_file,'w') as refresh:
        header = 'Module,Bypass,Instance_name,flow,Is_Unique,Tag,Agg_to_Module_Test,Agg_to_module_SKU,AGGregate_toSOC'
        refresh.write(header + '\n')
        for line in Sorted_tag_line:
            full_name = line.split(',')[0].strip()+"::"+line.split(',')[2].strip()
            if full_name in ignore_list:
                continue
            if line.split(',')[1]!='1':
                if line.split(',')[3].strip()!='DEDC' and line.split(',')[3].strip()!='None':
                    refresh.write(line+'\n')
                    if len(line.split(',')) < 9:
                        errors += 1
            else:
                bypassed.append(line)

        for line in bypassed:
            if line.split(',')[3].strip() != 'DEDC' and line.split(',')[3].strip() != 'None':
                refresh.write(line+'\n')
    return errors

def Read_ignore_list_file(ignore_file):
    ignore_list = []
    if os.path.isfile(ignore_file):
        with open(ignore_file, 'r') as f:
            for line in f:
                ignore_list.append(line.strip())
    return ignore_list

if __name__ == '__main__':
    if len(sys.argv) < 5:
        print("Usage: python GFX_tags.py <TP_root_path> <file_list_path> <Agg_address> <ignore_file>")
        print("  TP_root_path   : Root folder of the test program (e.g. I:\\...\\CRISDJ2)")
        print("  file_list_path : Text file listing .mtpl module paths (one per line)")
        print("  Agg_address    : Path to the SOC-level aggregate .mtpl file")
        print("  ignore_file    : Path to the ignore list text file")
        #sys.exit(1)

    current_dir=os.getcwd()
    file_list_path = sys.argv[1]
    Agg_address   = sys.argv[2]
    ignore_file   = sys.argv[3]

    if not os.path.isdir(current_dir):
        print(f"TP root path '{current_dir}' not found or is not a directory")
        sys.exit(1)
    if not os.path.isfile(Agg_address):
        print(f"MTPL file '{Agg_address}' not found")
        sys.exit(1)
    if not os.path.isfile(file_list_path):
        print(f"File list '{file_list_path}' not found")
        sys.exit(1)
    if not os.path.isfile(ignore_file):
        print(f"Ignore list file '{ignore_file}' not found")
        sys.exit(1)
    output_dir = os.path.join(current_dir, 'PDEDebug')
    if not os.path.exists(output_dir):
        os.makedirs(output_dir)

    merged_list=[]

    with open(file_list_path, 'r', encoding='utf-8') as f:
        for line in f:
            S = line.strip().strip('"').strip("'")
            if not S or S.startswith('#'):
                continue

            # Support entries like .\Modules\...\foo.mtpl in file_list.
            if S.startswith('.\\') or S.startswith('./'):
                S = S[2:]

            if os.path.isabs(S):
                file = os.path.normpath(S)
            else:
                file = os.path.normpath(os.path.join(current_dir, S))

            if os.path.isfile(file) and file.lower().endswith('.mtpl'):
                print('Start parsing '+file+'.........')

                with open(file,'r') as mtpl_file:
                    module_content = mtpl_file.readlines()
                    gfxsb_list, gfxagg_list, UserDefinition_list = Gfxsb_UserDefinition_AggEval_start_end(module_content)

                    with open(Agg_address,"r") as Agg_file:
                        TPI_Agg_content=Agg_file.readlines()
                        Agg_list=TPI_AggEval_start_end(TPI_Agg_content)

                        UserDefinition_tag_line = UserDefinition_Agg_tag(UserDefinition_list,gfxagg_list,Agg_list,module_content,TPI_Agg_content)
                        Gfxsb_Tag_line = Gfxsb_Agg_tag(gfxsb_list,gfxagg_list,Agg_list,module_content,TPI_Agg_content)

                        merged_list.extend(UserDefinition_tag_line + Gfxsb_Tag_line)

    errors = Output_to_csv(merged_list, output_dir, ignore_file)

    print('Tag exetracted!')

    if errors > 0:
        print(f"Warning: {errors} tags have missing Agg_to_module_SKU or AGGregate_toSOC values.")
        sys.exit(1)
    else:
        print("All tags have complete Agg_to_module_SKU and AGGregate_toSOC values.")
        sys.exit(0)
