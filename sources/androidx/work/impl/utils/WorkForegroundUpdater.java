package androidx.work.impl.utils;

import android.content.Context;
import androidx.work.ForegroundInfo;
import androidx.work.ForegroundUpdater;
import androidx.work.ListenableFutureKt;
import androidx.work.Logger;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.foreground.ForegroundProcessor;
import androidx.work.impl.foreground.SystemForegroundDispatcher;
import androidx.work.impl.model.WorkGenerationalId;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao;
import androidx.work.impl.model.WorkSpecKt;
import androidx.work.impl.utils.WorkForegroundUpdater;
import androidx.work.impl.utils.taskexecutor.WorkManagerTaskExecutor;
import com.google.common.util.concurrent.ListenableFuture;
import java.util.UUID;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class WorkForegroundUpdater implements ForegroundUpdater {
    public static final /* synthetic */ int d = 0;
    public final WorkManagerTaskExecutor a;
    public final ForegroundProcessor b;
    public final WorkSpecDao c;

    static {
        Logger.tagWithPrefix("WMFgUpdater");
    }

    public WorkForegroundUpdater(WorkDatabase workDatabase, ForegroundProcessor foregroundProcessor, WorkManagerTaskExecutor workManagerTaskExecutor) {
        this.b = foregroundProcessor;
        this.a = workManagerTaskExecutor;
        this.c = workDatabase.h();
    }

    @Override // androidx.work.ForegroundUpdater
    public ListenableFuture<Void> setForegroundAsync(final Context context, final UUID uuid, final ForegroundInfo foregroundInfo) {
        return ListenableFutureKt.a(this.a.getSerialTaskExecutor(), "setForegroundAsync", new Function0() { // from class: vg2
            @Override // kotlin.jvm.functions.Function0
            public final Object invoke() {
                int i = WorkForegroundUpdater.d;
                String string = uuid.toString();
                WorkForegroundUpdater workForegroundUpdater = this.a;
                WorkSpec workSpec = workForegroundUpdater.c.getWorkSpec(string);
                if (workSpec == null || workSpec.state.isFinished()) {
                    my1.k("Calls to setForegroundAsync() must complete before a ListenableWorker signals completion of work by returning an instance of Result.");
                    return null;
                }
                ForegroundProcessor foregroundProcessor = workForegroundUpdater.b;
                ForegroundInfo foregroundInfo2 = foregroundInfo;
                foregroundProcessor.a(string, foregroundInfo2);
                WorkGenerationalId workGenerationalIdGenerationalId = WorkSpecKt.generationalId(workSpec);
                Context context2 = context;
                context2.startService(SystemForegroundDispatcher.createNotifyIntent(context2, workGenerationalIdGenerationalId, foregroundInfo2));
                return null;
            }
        });
    }
}
