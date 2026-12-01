package androidx.work.impl.utils;

import android.os.Build;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.work.Configuration;
import androidx.work.Constraints;
import androidx.work.Data;
import androidx.work.WorkRequest;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.workers.ConstraintTrackingWorker;
import androidx.work.impl.workers.ConstraintTrackingWorkerKt;
import defpackage.ap;
import defpackage.b2;
import defpackage.im0;
import defpackage.jj1;
import defpackage.mg2;
import defpackage.vo;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EnqueueUtilsKt {
    public static final String ARGUMENT_REMOTE_LISTENABLE_WORKER_NAME = "androidx.work.multiprocess.RemoteListenableDelegatingWorker.ARGUMENT_REMOTE_LISTENABLE_WORKER_NAME";
    public static final String ARGUMENT_SERVICE_CLASS_NAME = "androidx.work.impl.workers.RemoteListenableWorker.ARGUMENT_CLASS_NAME";
    public static final String ARGUMENT_SERVICE_PACKAGE_NAME = "androidx.work.impl.workers.RemoteListenableWorker.ARGUMENT_PACKAGE_NAME";
    public static final String REMOTE_DELEGATING_LISTENABLE_WORKER_CLASS_NAME = "androidx.work.multiprocess.RemoteListenableDelegatingWorker";

    public static final void a(WorkDatabase workDatabase, Configuration configuration, mg2 mg2Var) {
        int i;
        workDatabase.getClass();
        configuration.getClass();
        if (Build.VERSION.SDK_INT < 24) {
            return;
        }
        ArrayList arrayListK = vo.k(mg2Var);
        int i2 = 0;
        while (!arrayListK.isEmpty()) {
            mg2 mg2Var2 = (mg2) ap.C(arrayListK);
            List list = mg2Var2.d;
            list.getClass();
            if (list.isEmpty()) {
                i = 0;
            } else {
                Iterator it = list.iterator();
                i = 0;
                while (it.hasNext()) {
                    if (((WorkRequest) it.next()).getWorkSpec().constraints.hasContentUriTriggers() && (i = i + 1) < 0) {
                        throw new ArithmeticException("Count overflow has happened.");
                    }
                }
            }
            i2 += i;
            List list2 = mg2Var2.g;
            if (list2 != null) {
                arrayListK.addAll(list2);
            }
        }
        if (i2 == 0) {
            return;
        }
        int iCountNonFinishedContentUriTriggerWorkers = workDatabase.h().countNonFinishedContentUriTriggerWorkers();
        int contentUriTriggerWorkersLimit = configuration.getContentUriTriggerWorkersLimit();
        if (iCountNonFinishedContentUriTriggerWorkers + i2 <= contentUriTriggerWorkersLimit) {
            return;
        }
        StringBuilder sb = new StringBuilder("Too many workers with contentUriTriggers are enqueued:\ncontentUriTrigger workers limit: ");
        sb.append(contentUriTriggerWorkersLimit);
        sb.append(";\nalready enqueued count: ");
        sb.append(iCountNonFinishedContentUriTriggerWorkers);
        sb.append(";\ncurrent enqueue operation count: ");
        jj1.h(b2.r(sb, ".\nTo address this issue you can: \n1. enqueue less workers or batch some of workers with content uri triggers together;\n2. increase limit via Configuration.Builder.setContentUriTriggerWorkersLimit;\nPlease beware that workers with content uri triggers immediately occupy slots in JobScheduler so no updates to content uris are missed.", i2));
    }

    public static final WorkSpec b(List list, WorkSpec workSpec) {
        list.getClass();
        workSpec.getClass();
        WorkSpec workSpecTryDelegateRemoteListenableWorker = tryDelegateRemoteListenableWorker(workSpec);
        if (Build.VERSION.SDK_INT <= 25) {
            workSpecTryDelegateRemoteListenableWorker.getClass();
            Constraints constraints = workSpecTryDelegateRemoteListenableWorker.constraints;
            String str = workSpecTryDelegateRemoteListenableWorker.workerClassName;
            if (!im0.c(str, ConstraintTrackingWorker.class.getName()) && (constraints.requiresBatteryNotLow() || constraints.requiresStorageNotLow())) {
                return workSpecTryDelegateRemoteListenableWorker.copy((33554430 & 1) != 0 ? workSpecTryDelegateRemoteListenableWorker.id : null, (33554430 & 2) != 0 ? workSpecTryDelegateRemoteListenableWorker.state : null, (33554430 & 4) != 0 ? workSpecTryDelegateRemoteListenableWorker.workerClassName : ConstraintTrackingWorker.class.getName(), workSpecTryDelegateRemoteListenableWorker.inputMergerClassName, (33554430 & 16) != 0 ? workSpecTryDelegateRemoteListenableWorker.input : new Data.Builder().putAll(workSpecTryDelegateRemoteListenableWorker.input).putString(ConstraintTrackingWorkerKt.ARGUMENT_CLASS_NAME, str).build(), workSpecTryDelegateRemoteListenableWorker.output, workSpecTryDelegateRemoteListenableWorker.initialDelay, workSpecTryDelegateRemoteListenableWorker.intervalDuration, workSpecTryDelegateRemoteListenableWorker.flexDuration, workSpecTryDelegateRemoteListenableWorker.constraints, (33554430 & 1024) != 0 ? workSpecTryDelegateRemoteListenableWorker.runAttemptCount : 0, workSpecTryDelegateRemoteListenableWorker.backoffPolicy, workSpecTryDelegateRemoteListenableWorker.backoffDelayDuration, (33554430 & 8192) != 0 ? workSpecTryDelegateRemoteListenableWorker.lastEnqueueTime : 0L, workSpecTryDelegateRemoteListenableWorker.minimumRetentionDuration, workSpecTryDelegateRemoteListenableWorker.scheduleRequestedAt, workSpecTryDelegateRemoteListenableWorker.expedited, workSpecTryDelegateRemoteListenableWorker.outOfQuotaPolicy, (33554430 & 262144) != 0 ? workSpecTryDelegateRemoteListenableWorker.a : 0, (33554430 & AccessibilityNodeInfoCompat.ACTION_COLLAPSE) != 0 ? workSpecTryDelegateRemoteListenableWorker.b : 0, (33554430 & AccessibilityNodeInfoCompat.ACTION_DISMISS) != 0 ? workSpecTryDelegateRemoteListenableWorker.c : 0L, (33554430 & AccessibilityNodeInfoCompat.ACTION_SET_TEXT) != 0 ? workSpecTryDelegateRemoteListenableWorker.d : 0, workSpecTryDelegateRemoteListenableWorker.e, workSpecTryDelegateRemoteListenableWorker.f, workSpecTryDelegateRemoteListenableWorker.g);
            }
        }
        return workSpecTryDelegateRemoteListenableWorker;
    }

    public static final WorkSpec tryDelegateRemoteListenableWorker(WorkSpec workSpec) {
        workSpec.getClass();
        boolean zHasKeyWithValueOfType = workSpec.input.hasKeyWithValueOfType(ARGUMENT_REMOTE_LISTENABLE_WORKER_NAME, String.class);
        boolean zHasKeyWithValueOfType2 = workSpec.input.hasKeyWithValueOfType(ARGUMENT_SERVICE_PACKAGE_NAME, String.class);
        boolean zHasKeyWithValueOfType3 = workSpec.input.hasKeyWithValueOfType(ARGUMENT_SERVICE_CLASS_NAME, String.class);
        if (zHasKeyWithValueOfType || !zHasKeyWithValueOfType2 || !zHasKeyWithValueOfType3) {
            return workSpec;
        }
        return workSpec.copy((33554430 & 1) != 0 ? workSpec.id : null, (33554430 & 2) != 0 ? workSpec.state : null, (33554430 & 4) != 0 ? workSpec.workerClassName : REMOTE_DELEGATING_LISTENABLE_WORKER_CLASS_NAME, workSpec.inputMergerClassName, (33554430 & 16) != 0 ? workSpec.input : new Data.Builder().putAll(workSpec.input).putString(ARGUMENT_REMOTE_LISTENABLE_WORKER_NAME, workSpec.workerClassName).build(), workSpec.output, workSpec.initialDelay, workSpec.intervalDuration, workSpec.flexDuration, workSpec.constraints, (33554430 & 1024) != 0 ? workSpec.runAttemptCount : 0, workSpec.backoffPolicy, workSpec.backoffDelayDuration, (33554430 & 8192) != 0 ? workSpec.lastEnqueueTime : 0L, workSpec.minimumRetentionDuration, workSpec.scheduleRequestedAt, workSpec.expedited, workSpec.outOfQuotaPolicy, (33554430 & 262144) != 0 ? workSpec.a : 0, (33554430 & AccessibilityNodeInfoCompat.ACTION_COLLAPSE) != 0 ? workSpec.b : 0, (33554430 & AccessibilityNodeInfoCompat.ACTION_DISMISS) != 0 ? workSpec.c : 0L, (33554430 & AccessibilityNodeInfoCompat.ACTION_SET_TEXT) != 0 ? workSpec.d : 0, workSpec.e, workSpec.f, workSpec.g);
    }
}
