import sys
import pandas as pd
from datetime import datetime, timedelta
import smtplib
from email.mime.text import MIMEText
from email.mime.multipart import MIMEMultipart
from jinja2 import Template, Environment

SMTP_SERVER = "smtp.intel.com"
SENDER = "no_reply@intel.com"
#RECEIVER_WEEKLY = ["cake_validation_receiver_weekly1@eclists.intel.com"]
#RECEIVER_DAILY_PRODUCTION = ["cake_validation_receiver_daily@eclists.intel.com"]
# RECEIVER_DAILY_BETA = ["kevin.zou@intel.com", "tao2.liu@intel.com", "gerras.lv@intel.com", "jason.chen@intel.com"]
# RECEIVER_WEEKLY = ["zhiyong.sun@intel.com", "cary.kaijun.li@intel.com", "nian.lin@intel.com", "xiudong.yang@intel.com", "marvin.chen@intel.com", "wenting.li@intel.com", "kevin.zou@intel.com", "tao2.liu@intel.com"]
# RECEIVER_WEEKLY = ["kevin.zou@intel.com"]
# RECEIVER_DAILY_PRODUCTION = ["kevin.zou@intel.com"]
RECEIVER_DAILY_PRODUCTION = ["yanfei.chen@intel.com"]
RECEIVER_DAILY_BETA = ["yanfei.chen@intel.com"]
RECEIVER_WEEKLY = ["yanfei.chen@intel.com"]
torch_version = sys.argv[1]
blankie_version = sys.argv[2]
cake_production_version = sys.argv[3]
# cake_beta_version = sys.argv[4]
cake_beta_version = "NONE"
csv_file = sys.argv[5]

template_str = '''<html>
     <head>
     </head>
     <body>
     <p>&nbsp;</p>
     <h2 align="center" style="text-decoration: underline;">Automated Cake Validation Summary</h2>
     {% if content_type == "production" or content_type == "both" %}
     <h3 align="center">Cake Version: {{ cake_production_version }}(production)<br>Blankie Version: {{ blankie_version }}<br>Torch Version: {{ torch_version }}</h3>
     <table align="center" width="1000" border="1">
     <tbody>
     <tr>
     <th width="213" style="background-color:deepskyblue" scope="col">Product</th>
     <th width="96" style="background-color:deepskyblue" scope="col">Branch</th>
     <th width="96" style="background-color:deepskyblue" scope="col">NuGet Restore</th>
     <th width="96" style="background-color:deepskyblue" scope="col">Torch Fixer</th>
     <th width="96" style="background-color:deepskyblue" scope="col">Torch Build</th>
     <th width="96" style="background-color:deepskyblue" scope="col">TRC Runner</th>
     <th width="96" style="background-color:deepskyblue" scope="col">Blankie Export</th>
     <th width="96" style="background-color:deepskyblue" scope="col">Cake Rename</th>
    </tr>
    {% for record in records %}
    {% if record[2] == 'production' %}
     <tr>
     <td><strong><a href="https://github.com/intel-sandbox/MPE_CD_TP_TOOLS/actions/runs/{{ record[0] }}" >{{record[1]}}</a></strong></td>
     <td><a href="https://github.com/intel-restricted/applications.manufacturing.ate-test.torch.{{ record[1] }}/tree/{{ record[3] }}">{{ record[3] }}</a></td>
     {% if record[4] == "FAIL" %}
        <td style="background-color:red">:x: {{record[4]}}</td>
     {% else %}
        <td style="background-color:lawngreen">:heavy_check_mark: {{record[4]}}</td>
     {% endif %}
     {% if record[5] == "FAIL" %}
        <td style="background-color:red">:x: {{record[5]}}</td>
     {% else %}
        <td style="background-color:lawngreen">:heavy_check_mark: {{record[5]}}</td>
     {% endif %}
     {% if record[6] == "FAIL" %}
        <td style="background-color:red">:x: {{record[6]}}</td>
     {% else %}
        <td style="background-color:lawngreen">:heavy_check_mark: {{record[6]}}</td>
     {% endif %}
     {% if record[7] == "FAIL" %}
        <td style="background-color:red">:x: {{record[7]}}</td>
     {% else %}
        <td style="background-color:lawngreen">:heavy_check_mark: {{record[7]}}</td>
     {% endif %}
     {% if record[8] == "FAIL" %}
        <td style="background-color:red">:x: {{record[8]}}</td>
     {% else %}
        <td style="background-color:lawngreen">:heavy_check_mark: {{record[8]}}</td>
     {% endif %}
     {% if record[9] == "FAIL" %}
        <td style="background-color:red">:x: {{record[9]}}</td>
     {% else %}
        <td style="background-color:lawngreen">:heavy_check_mark: {{record[9]}}</td>
     {% endif %}
    </tr>
    {% endif %}
    {% endfor %}
    </tbody>
    </table>
    {% endif %}
    {% if content_type == "beta" or content_type == "both" %}
    <h3 align="center">Cake Version: {{ cake_beta_version }}(beta)<br>Blankie Version: {{ blankie_version }}<br>Torch Version: {{ torch_version }}</h3>
    <table align="center" width="1000" border="1">
     <tbody>
     <tr>
     <th width="213" style="background-color:deepskyblue" scope="col">Product</th>
     <th width="96" style="background-color:deepskyblue" scope="col">Branch</th>
     <th width="96" style="background-color:deepskyblue" scope="col">NuGet Restore</th>
     <th width="96" style="background-color:deepskyblue" scope="col">Torch Fixer</th>
     <th width="96" style="background-color:deepskyblue" scope="col">Torch Build</th>
     <th width="96" style="background-color:deepskyblue" scope="col">TRC Runner</th>
     <th width="96" style="background-color:deepskyblue" scope="col">Blankie Export</th>
     <th width="96" style="background-color:deepskyblue" scope="col">Cake Rename</th>
    </tr>
     <tr>
     {% for record in records %}
     {%  if record[2] == "beta" %}
     <tr>
     <td><strong><a href="https://github.com/intel-sandbox/MPE_CD_TP_TOOLS/actions/runs/{{ record[0] }}" >{{record[1]}}</a></strong></td>
     <td><a href="https://github.com/intel-restricted/applications.manufacturing.ate-test.torch.{{ record[1] }}/tree/{{ record[3] }}">{{ record[3] }}</a></td>
     {% if record[4] == "FAIL" %}
        <td style="background-color:red">:x: {{record[4]}}</td>
     {% else %}
        <td style="background-color:lawngreen">:heavy_check_mark: {{record[4]}}</td>
     {% endif %}
     {% if record[5] == "FAIL" %}
        <td style="background-color:red">:x: {{record[5]}}</td>
     {% else %}
        <td style="background-color:lawngreen">:heavy_check_mark: {{record[5]}}</td>
     {% endif %}
     {% if record[6] == "FAIL" %}
        <td style="background-color:red">:x: {{record[6]}}</td>
     {% else %}
        <td style="background-color:lawngreen">:heavy_check_mark: {{record[6]}}</td>
     {% endif %}
     {% if record[7] == "FAIL" %}
        <td style="background-color:red">:x: {{record[7]}}</td>
     {% else %}
        <td style="background-color:lawngreen">:heavy_check_mark: {{record[7]}}</td>
     {% endif %}
     {% if record[8] == "FAIL" %}
        <td style="background-color:red">:x: {{record[8]}}</td>
     {% else %}
        <td style="background-color:lawngreen">:heavy_check_mark: {{record[8]}}</td>
     {% endif %}
     {% if record[9] == "FAIL" %}
        <td style="background-color:red">:x: {{record[9]}}</td>
     {% else %}
        <td style="background-color:lawngreen">:heavy_check_mark: {{record[9]}}</td>
     {% endif %}
    </tr>
    {% endif %}
    {% endfor %}
    </tr>
     </tbody>
    </table>
    {% endif %}
     <p align="center">To view the build result, click on the Product URL.<br>To access the Test Program repository, click on the Branch URL.</p>
     <p align="center"><font color="blue"><strong>*** This table indicates the live cake validation result as of {{ date }} ***</strong></font></p>
     </body>
</html>
'''
subscribe_string = """

### Subscribe daily email report
<span>Click the button to subscribe daily cake validation email report</span>
</br>
<span>
<a href="mailto:sympa@eclists.intel.com?subject=subscribe%20cake_validation_receiver_daily&amp;body=Send%20this%20email%20to%20subscribe%20to%20cake_validation_receiver_daily%20">
   <img src="runner/subscribe.svg" alt="Subscribe to cake_validation_receiver_daily">
</a> </span>
### Unsubscribe daily email report
<span>Click the button to unsubscribe daily cake validation email report</span>
</br>
<span>
<a href="mailto:sympa@eclists.intel.com?subject=unsubscribe%20cake_validation_receiver_daily&amp;body=Send%20this%20email%20to%20unsubscribe%20to%20cake_validation_receiver_daily%20">
   <img src="runner/unsubscribe.svg" alt="Unsubscribe to cake_validation_receiver_daily">
</a> </span>
### Subscribe weekly email report
<span>Click the button to subscribe weekly cake validation email report</span>
</br>
<span>
<a href="mailto:sympa@eclists.intel.com?subject=subscribe%20cake_validation_receiver_weekly1&amp;body=Send%20this%20email%20to%20subscribe%20to%20cake_validation_receiver_weekly1%20">
   <img src="runner/subscribe.svg" alt="Subscribe to cake_validation_receiver_weekly">
</a> </span>
### Unsubscribe weekly email report
<span>Click the button to unsubscribe weekly cake validation email report</span>
</br>
<span>
<a href="mailto:sympa@eclists.intel.com?subject=unsubscribe%20cake_validation_receiver_weekly1&amp;body=Send%20this%20email%20to%20unsubscribe%20to%20cake_validation_receiver_weekly1%20">
   <img src="runner/unsubscribe.svg" alt="Unsubscribe to cake_validation_receiver_weekly">
</a></span>
"""

def gen_readme(content_type):
    """
    :param content_type: beta,production,both
    :return:
    """
    df = pd.read_csv(csv_file, header=None)
    records = df.values.tolist()
    date = datetime.now().strftime('%Y-%m-%d %H-%M-%S')
    env = Environment(
        trim_blocks=True,
        lstrip_blocks=True
    )
    template = env.from_string(template_str)
    render_html = template.render(content_type=content_type, records=records, date=date, torch_version=torch_version, blankie_version=blankie_version, cake_beta_version=cake_beta_version, cake_production_version=cake_production_version)
    
    return render_html


def get_work_week():
    today = datetime.today()
    year_start = datetime(today.year, 1, 1)
    while year_start.weekday() > 4:
        year_start += timedelta(days=1)
    days_difference = (today - year_start).days
    work_weeks = (days_difference // 7) + 1
    return f"WW{work_weeks}"


def email_content_modify(original_content):
    return_content = original_content.replace(":heavy_check_mark: ", "")
    return_content = return_content.replace(":x: ", "")
    return return_content

def send_mail(sender_email, receiver_email, smtp_server, subject, content):
    port = 25
    message = MIMEMultipart()
    message["From"] = sender_email
    message["To"] = ",".join(receiver_email)
    message["Subject"] = subject
    part1 = MIMEText(content, "html")
    message.attach(part1)
    try:
        server = smtplib.SMTP(smtp_server, port)
        server.starttls()  # 启用TLS
        server.sendmail(sender_email, receiver_email, message.as_string())  # 发送邮件
    except Exception as e:
        print(f"Send mail failed: {e}")
    finally:
        server.quit()


if __name__ == "__main__":
    # Update readme to show latest report
    report_production = gen_readme("production")
    # print(report_production)
    report_beta = gen_readme("beta")
    # print(report_beta)
    report_both = gen_readme("both")
    readme = report_both + subscribe_string
    with open('README.md', 'w') as file:
        # Write a string to the file
        file.write(readme)
    # Send email
    email_production = ""
    email_beta = ""
    email_both = ""
    html_content_production = email_content_modify(report_production)
    html_content_beta = email_content_modify(report_beta)
    html_content_both = email_content_modify(report_both)
    today = datetime.today().strftime("%A")
    if today == "Monday":
        print("Send weekly report")
        send_mail(SENDER, RECEIVER_WEEKLY, SMTP_SERVER, f"Cake Validation Weekly Report {get_work_week()}", html_content_both)
    else:
        print("Send daily report")
        send_mail(SENDER, RECEIVER_DAILY_PRODUCTION, SMTP_SERVER, f"Cake Production Validation Daily Report {datetime.now().strftime('%Y-%m-%d')}", html_content_production)
        send_mail(SENDER, RECEIVER_DAILY_BETA, SMTP_SERVER, f"Cake Beta Validation Daily Report {datetime.now().strftime('%Y-%m-%d')}", html_content_beta)



