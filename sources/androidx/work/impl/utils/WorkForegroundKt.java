package androidx.work.impl.utils;

import android.content.Context;
import android.os.Build;
import androidx.work.ForegroundUpdater;
import androidx.work.ListenableWorker;
import androidx.work.Logger;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.utils.taskexecutor.TaskExecutor;
import defpackage.oh;
import defpackage.qt;
import defpackage.ug2;
import defpackage.w82;
import defpackage.y23;
import java.util.concurrent.Executor;
import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkForegroundKt {
    public static final String a;

    static {
        String strTagWithPrefix = Logger.tagWithPrefix("WorkForegroundRunnable");
        strTagWithPrefix.getClass();
        a = strTagWithPrefix;
    }

    public static final Object workForeground(Context context, WorkSpec workSpec, ListenableWorker listenableWorker, ForegroundUpdater foregroundUpdater, TaskExecutor taskExecutor, Continuation<? super w82> continuation) throws Throwable {
        if (!workSpec.expedited || Build.VERSION.SDK_INT >= 31) {
            return w82.INSTANCE;
        }
        Executor mainThreadExecutor = taskExecutor.getMainThreadExecutor();
        mainThreadExecutor.getClass();
        Object objB = oh.b(y23.k(mainThreadExecutor), new ug2(listenableWorker, workSpec, foregroundUpdater, context, null), continuation);
        return objB == qt.COROUTINE_SUSPENDED ? objB : w82.INSTANCE;
    }
}
