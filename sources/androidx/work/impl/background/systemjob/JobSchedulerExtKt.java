package androidx.work.impl.background.systemjob;

import android.app.job.JobInfo;
import android.app.job.JobScheduler;
import android.content.Context;
import android.os.Build;
import androidx.work.Logger;
import defpackage.kn0;
import defpackage.ln0;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class JobSchedulerExtKt {
    public static final String WORKMANAGER_NAMESPACE = "androidx.work.systemjobscheduler";
    public static final String a;

    static {
        String strTagWithPrefix = Logger.tagWithPrefix("SystemJobScheduler");
        strTagWithPrefix.getClass();
        a = strTagWithPrefix;
    }

    public static final List<JobInfo> getSafePendingJobs(JobScheduler jobScheduler) {
        jobScheduler.getClass();
        try {
            kn0.INSTANCE.getClass();
            List<JobInfo> allPendingJobs = jobScheduler.getAllPendingJobs();
            allPendingJobs.getClass();
            return allPendingJobs;
        } catch (Throwable th) {
            Logger.get().error(a, "getAllPendingJobs() is not reliable on this device.", th);
            return null;
        }
    }

    public static final JobScheduler getWmJobScheduler(Context context) {
        context.getClass();
        Object systemService = context.getSystemService("jobscheduler");
        systemService.getClass();
        JobScheduler jobScheduler = (JobScheduler) systemService;
        if (Build.VERSION.SDK_INT < 34) {
            return jobScheduler;
        }
        ln0.INSTANCE.getClass();
        JobScheduler jobSchedulerForNamespace = jobScheduler.forNamespace("androidx.work.systemjobscheduler");
        jobSchedulerForNamespace.getClass();
        return jobSchedulerForNamespace;
    }
}
