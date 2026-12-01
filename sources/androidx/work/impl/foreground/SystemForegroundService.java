package androidx.work.impl.foreground;

import android.app.Notification;
import android.app.NotificationManager;
import android.content.Intent;
import android.os.Build;
import android.text.TextUtils;
import androidx.lifecycle.LifecycleService;
import androidx.work.Logger;
import defpackage.k02;
import defpackage.ua;
import defpackage.w23;
import java.util.UUID;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class SystemForegroundService extends LifecycleService implements k02 {
    public static final String e = Logger.tagWithPrefix("SystemFgService");
    public static SystemForegroundService f = null;
    public boolean b;
    public SystemForegroundDispatcher c;
    public NotificationManager d;

    public static SystemForegroundService getInstance() {
        return f;
    }

    public final void a() {
        this.d = (NotificationManager) getApplicationContext().getSystemService("notification");
        SystemForegroundDispatcher systemForegroundDispatcher = new SystemForegroundDispatcher(getApplicationContext());
        this.c = systemForegroundDispatcher;
        if (systemForegroundDispatcher.i != null) {
            Logger.get().error(SystemForegroundDispatcher.j, "A callback already exists.");
        } else {
            systemForegroundDispatcher.i = this;
        }
    }

    @Override // defpackage.k02
    public void cancelNotification(int i) {
        this.d.cancel(i);
    }

    @Override // defpackage.k02
    public void notify(int i, Notification notification) {
        this.d.notify(i, notification);
    }

    @Override // androidx.lifecycle.LifecycleService, android.app.Service
    public final void onCreate() {
        super.onCreate();
        f = this;
        a();
    }

    @Override // androidx.lifecycle.LifecycleService, android.app.Service
    public final void onDestroy() {
        super.onDestroy();
        this.c.b();
    }

    @Override // android.app.Service
    public final int onStartCommand(Intent intent, int i, int i2) {
        super.onStartCommand(intent, i, i2);
        boolean z = false;
        if (this.b) {
            Logger.get().info(e, "Re-initializing SystemForegroundService after a request to shut-down.");
            this.c.b();
            a();
            this.b = false;
        }
        if (intent == null) {
            return 3;
        }
        SystemForegroundDispatcher systemForegroundDispatcher = this.c;
        systemForegroundDispatcher.getClass();
        String str = SystemForegroundDispatcher.j;
        String action = intent.getAction();
        if ("ACTION_START_FOREGROUND".equals(action)) {
            Logger.get().info(str, "Started foreground service " + intent);
            systemForegroundDispatcher.b.a(new w23(systemForegroundDispatcher, intent.getStringExtra("KEY_WORKSPEC_ID"), (byte) 16, z));
            systemForegroundDispatcher.a(intent);
            return 3;
        }
        if ("ACTION_NOTIFY".equals(action)) {
            systemForegroundDispatcher.a(intent);
            return 3;
        }
        if (!"ACTION_CANCEL_WORK".equals(action)) {
            if (!"ACTION_STOP_FOREGROUND".equals(action)) {
                return 3;
            }
            Logger.get().info(str, "Stopping foreground service");
            SystemForegroundService systemForegroundService = systemForegroundDispatcher.i;
            if (systemForegroundService == null) {
                return 3;
            }
            systemForegroundService.stop(i2);
            return 3;
        }
        Logger.get().info(str, "Stopping foreground work for " + intent);
        String stringExtra = intent.getStringExtra("KEY_WORKSPEC_ID");
        if (stringExtra == null || TextUtils.isEmpty(stringExtra)) {
            return 3;
        }
        systemForegroundDispatcher.a.cancelWorkById(UUID.fromString(stringExtra));
        return 3;
    }

    @Override // android.app.Service
    public final void onTimeout(int i) {
        if (Build.VERSION.SDK_INT >= 35) {
            return;
        }
        this.c.c(i, 2048);
    }

    @Override // defpackage.k02
    public void startForeground(int i, int i2, Notification notification) {
        int i3 = Build.VERSION.SDK_INT;
        if (i3 >= 31) {
            ua.D(this, i, notification, i2);
        } else if (i3 >= 29) {
            ua.C(this, i, notification, i2);
        } else {
            startForeground(i, notification);
        }
    }

    @Override // defpackage.k02
    public void stop(int i) {
        this.b = true;
        Logger.get().debug(e, "Shutting down.");
        if (Build.VERSION.SDK_INT >= 26) {
            stopForeground(true);
        }
        f = null;
        stopSelf(i);
    }

    public final void onTimeout(int i, int i2) {
        this.c.c(i, i2);
    }
}
