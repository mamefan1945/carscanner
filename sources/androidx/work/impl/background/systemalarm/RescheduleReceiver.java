package androidx.work.impl.background.systemalarm;

import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import androidx.work.Logger;
import defpackage.yg2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class RescheduleReceiver extends BroadcastReceiver {
    public static final String a = Logger.tagWithPrefix("RescheduleReceiver");

    @Override // android.content.BroadcastReceiver
    public final void onReceive(Context context, Intent intent) {
        Logger.get().debug(a, "Received intent " + intent);
        try {
            yg2 yg2VarB = yg2.b(context);
            BroadcastReceiver.PendingResult pendingResultGoAsync = goAsync();
            yg2VarB.getClass();
            synchronized (yg2.o) {
                try {
                    BroadcastReceiver.PendingResult pendingResult = yg2VarB.i;
                    if (pendingResult != null) {
                        pendingResult.finish();
                    }
                    yg2VarB.i = pendingResultGoAsync;
                    if (yg2VarB.h) {
                        pendingResultGoAsync.finish();
                        yg2VarB.i = null;
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
        } catch (IllegalStateException e) {
            Logger.get().error(a, "Cannot reschedule jobs. WorkManager needs to be initialized via a ContentProvider#onCreate() or an Application#onCreate().", e);
        }
    }
}
