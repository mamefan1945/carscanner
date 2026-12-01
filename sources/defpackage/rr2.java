package defpackage;

import android.R;
import android.app.Notification;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.Context;
import android.content.Intent;
import android.os.Binder;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcelable;
import androidx.work.multiprocess.RemoteWorkManager;
import com.google.android.play.core.assetpacks.ExtractionForegroundService;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rr2 extends vm3 {
    public final zm2 a;
    public final Context b;
    public final iu2 c;
    public final ng3 d;
    public final h13 e;
    public final NotificationManager f;

    public rr2(Context context, iu2 iu2Var, ng3 ng3Var, h13 h13Var) {
        super("com.google.android.play.core.assetpacks.protocol.IAssetPackExtractionService");
        this.a = new zm2("AssetPackExtractionService");
        this.b = context;
        this.c = iu2Var;
        this.d = ng3Var;
        this.e = h13Var;
        this.f = (NotificationManager) context.getSystemService("notification");
    }

    @Override // defpackage.vm3
    public final void g1(Bundle bundle, en3 en3Var) {
        synchronized (this) {
            try {
                this.a.a("updateServiceState AIDL call", new Object[0]);
                if (y03.a(this.b)) {
                    String[] packagesForUid = this.b.getPackageManager().getPackagesForUid(Binder.getCallingUid());
                    if (packagesForUid != null && Arrays.asList(packagesForUid).contains("com.android.vending")) {
                        int i = bundle.getInt("action_type");
                        this.e.b(en3Var);
                        if (i != 1) {
                            if (i == 2) {
                                this.d.a(false);
                                this.e.a();
                                return;
                            } else {
                                this.a.b("Unknown action type received: %d", Integer.valueOf(i));
                                en3Var.s1(new Bundle());
                                return;
                            }
                        }
                        int i2 = Build.VERSION.SDK_INT;
                        if (i2 >= 26) {
                            h1(bundle.getString("notification_channel_name"));
                        }
                        this.d.a(true);
                        h13 h13Var = this.e;
                        String string = bundle.getString("notification_title");
                        String string2 = bundle.getString("notification_subtext");
                        long j = bundle.getLong("notification_timeout", RemoteWorkManager.DEFAULT_SESSION_TIMEOUT_MILLIS);
                        Parcelable parcelable = bundle.getParcelable("notification_on_click_intent");
                        Notification.Builder timeoutAfter = i2 >= 26 ? new Notification.Builder(this.b, "playcore-assetpacks-service-notification-channel").setTimeoutAfter(j) : new Notification.Builder(this.b).setPriority(-2);
                        if (parcelable instanceof PendingIntent) {
                            timeoutAfter.setContentIntent((PendingIntent) parcelable);
                        }
                        Notification.Builder ongoing = timeoutAfter.setSmallIcon(R.drawable.stat_sys_download).setOngoing(false);
                        if (string == null) {
                            string = "Downloading additional file";
                        }
                        Notification.Builder contentTitle = ongoing.setContentTitle(string);
                        if (string2 == null) {
                            string2 = "Transferring";
                        }
                        contentTitle.setSubText(string2);
                        int i3 = bundle.getInt("notification_color");
                        if (i3 != 0) {
                            timeoutAfter.setColor(i3).setVisibility(-1);
                        }
                        h13Var.e = timeoutAfter.build();
                        this.b.bindService(new Intent(this.b, (Class<?>) ExtractionForegroundService.class), this.e, 1);
                        return;
                    }
                }
                en3Var.s1(new Bundle());
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final synchronized void h1(String str) {
        if (str == null) {
            str = "File downloads by Play";
        }
        try {
            this.f.createNotificationChannel(new NotificationChannel("playcore-assetpacks-service-notification-channel", str, 2));
        } catch (Throwable th) {
            throw th;
        }
    }
}
