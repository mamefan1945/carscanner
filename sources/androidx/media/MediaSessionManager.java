package androidx.media;

import android.content.ComponentName;
import android.content.Context;
import android.content.pm.PackageManager;
import android.os.Build;
import android.provider.Settings;
import android.text.TextUtils;
import android.util.Log;
import defpackage.cs;
import defpackage.dx;
import defpackage.jj1;
import defpackage.ty0;
import defpackage.uy0;
import defpackage.vy0;
import defpackage.wy0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public final class MediaSessionManager {
    public static final boolean b = Log.isLoggable("MediaSessionManager", 3);
    public static final Object c = new Object();
    public static volatile MediaSessionManager d;
    public ty0 a;

    public static MediaSessionManager getSessionManager(Context context) {
        MediaSessionManager mediaSessionManager;
        if (context == null) {
            jj1.h("context cannot be null");
            return null;
        }
        synchronized (c) {
            try {
                if (d == null) {
                    Context applicationContext = context.getApplicationContext();
                    MediaSessionManager mediaSessionManager2 = new MediaSessionManager();
                    if (Build.VERSION.SDK_INT >= 28) {
                        vy0 vy0Var = new vy0(applicationContext);
                        mediaSessionManager2.a = vy0Var;
                    } else {
                        mediaSessionManager2.a = new ty0(applicationContext);
                    }
                    d = mediaSessionManager2;
                }
                mediaSessionManager = d;
            } catch (Throwable th) {
                throw th;
            }
        }
        return mediaSessionManager;
    }

    public boolean isTrustedForMediaControl(RemoteUserInfo remoteUserInfo) {
        if (remoteUserInfo == null) {
            jj1.h("userInfo should not be null");
            return false;
        }
        ty0 ty0Var = this.a;
        wy0 wy0Var = remoteUserInfo.a;
        Context context = ty0Var.a;
        int i = wy0Var.b;
        String str = wy0Var.a;
        int i2 = wy0Var.c;
        if (context.checkPermission("android.permission.MEDIA_CONTENT_CONTROL", i, i2) != 0) {
            try {
                if (ty0Var.a.getPackageManager().getApplicationInfo(str, 0) == null) {
                    return false;
                }
                if (!ty0Var.a(wy0Var, "android.permission.STATUS_BAR_SERVICE") && !ty0Var.a(wy0Var, "android.permission.MEDIA_CONTENT_CONTROL") && i2 != 1000) {
                    String string = Settings.Secure.getString(ty0Var.b, "enabled_notification_listeners");
                    if (string == null) {
                        return false;
                    }
                    for (String str2 : string.split(":")) {
                        ComponentName componentNameUnflattenFromString = ComponentName.unflattenFromString(str2);
                        if (componentNameUnflattenFromString == null || !componentNameUnflattenFromString.getPackageName().equals(str)) {
                        }
                    }
                    return false;
                }
            } catch (PackageManager.NameNotFoundException unused) {
                if (!ty0.c) {
                    return false;
                }
                Log.d("MediaSessionManager", "Package " + str + " doesn't exist");
                return false;
            }
        }
        return true;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static final class RemoteUserInfo {
        public static final String LEGACY_CONTROLLER = "android.media.session.MediaController";
        public static final int UNKNOWN_PID = -1;
        public static final int UNKNOWN_UID = -1;
        public final wy0 a;

        public RemoteUserInfo(String str, int i, int i2) {
            if (str == null) {
                cs.h("package shouldn't be null");
                throw null;
            }
            if (TextUtils.isEmpty(str)) {
                jj1.h("packageName should be nonempty");
                throw null;
            }
            if (Build.VERSION.SDK_INT < 28) {
                this.a = new wy0(str, i, i2);
                return;
            }
            uy0 uy0Var = new uy0(str, i, i2);
            dx.m(i, i2, str);
            this.a = uy0Var;
        }

        public final boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof RemoteUserInfo)) {
                return false;
            }
            return this.a.equals(((RemoteUserInfo) obj).a);
        }

        public String getPackageName() {
            return this.a.a;
        }

        public int getPid() {
            return this.a.b;
        }

        public int getUid() {
            return this.a.c;
        }

        public final int hashCode() {
            return this.a.hashCode();
        }

        public RemoteUserInfo(android.media.session.MediaSessionManager.RemoteUserInfo remoteUserInfo) {
            String packageName = remoteUserInfo.getPackageName();
            if (packageName != null) {
                if (!TextUtils.isEmpty(packageName)) {
                    this.a = new uy0(remoteUserInfo.getPackageName(), remoteUserInfo.getPid(), remoteUserInfo.getUid());
                    return;
                } else {
                    jj1.h("packageName should be nonempty");
                    throw null;
                }
            }
            cs.h("package shouldn't be null");
            throw null;
        }
    }
}
