package androidx.media;

import android.os.Binder;
import android.os.Bundle;
import android.os.Handler;
import android.os.Message;
import android.support.v4.media.MediaBrowserCompat;
import android.support.v4.media.session.MediaSessionCompat;
import android.text.TextUtils;
import android.util.Log;
import defpackage.dy0;
import defpackage.ey0;
import defpackage.fy0;
import defpackage.gv0;
import defpackage.hy0;
import defpackage.nk;
import defpackage.vl1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t extends Handler {
    public MediaBrowserServiceCompat a;

    public final void a(Runnable runnable) {
        if (Thread.currentThread() == getLooper().getThread()) {
            runnable.run();
        } else {
            post(runnable);
        }
    }

    @Override // android.os.Handler
    public final void handleMessage(Message message) {
        MediaBrowserServiceCompat mediaBrowserServiceCompat = this.a;
        if (mediaBrowserServiceCompat == null) {
            removeCallbacksAndMessages(null);
            return;
        }
        gv0 gv0Var = mediaBrowserServiceCompat.b;
        Bundle data = message.getData();
        byte b = 0;
        switch (message.what) {
            case 1:
                Bundle bundle = data.getBundle(MediaBrowserProtocol.DATA_ROOT_HINTS);
                MediaSessionCompat.ensureClassLoader(bundle);
                String string = data.getString(MediaBrowserProtocol.DATA_PACKAGE_NAME);
                int i = data.getInt(MediaBrowserProtocol.DATA_CALLING_PID);
                int i2 = data.getInt(MediaBrowserProtocol.DATA_CALLING_UID);
                hy0 hy0Var = new hy0(message.replyTo);
                MediaBrowserServiceCompat mediaBrowserServiceCompat2 = (MediaBrowserServiceCompat) gv0Var.b;
                if (string != null) {
                    for (String str : mediaBrowserServiceCompat2.getPackageManager().getPackagesForUid(i2)) {
                        if (str.equals(string)) {
                            mediaBrowserServiceCompat2.g.a(new s(i, i2, gv0Var, hy0Var, bundle, string));
                            return;
                        }
                    }
                }
                throw new IllegalArgumentException("Package/uid mismatch: uid=" + i2 + " package=" + string);
            case 2:
                ((MediaBrowserServiceCompat) gv0Var.b).g.a(new dy0(gv0Var, new hy0(message.replyTo), b == true ? 1 : 0));
                return;
            case 3:
                Bundle bundle2 = data.getBundle(MediaBrowserProtocol.DATA_OPTIONS);
                MediaSessionCompat.ensureClassLoader(bundle2);
                ((MediaBrowserServiceCompat) gv0Var.b).g.a(new fy0(gv0Var, new hy0(message.replyTo), data.getString(MediaBrowserProtocol.DATA_MEDIA_ITEM_ID), data.getBinder(MediaBrowserProtocol.DATA_CALLBACK_TOKEN), bundle2));
                return;
            case 4:
                ((MediaBrowserServiceCompat) gv0Var.b).g.a(new nk(gv0Var, new hy0(message.replyTo), data.getString(MediaBrowserProtocol.DATA_MEDIA_ITEM_ID), data.getBinder(MediaBrowserProtocol.DATA_CALLBACK_TOKEN), (byte) 1));
                return;
            case 5:
                String string2 = data.getString(MediaBrowserProtocol.DATA_MEDIA_ITEM_ID);
                vl1 vl1Var = (vl1) data.getParcelable(MediaBrowserProtocol.DATA_RESULT_RECEIVER);
                hy0 hy0Var2 = new hy0(message.replyTo);
                gv0Var.getClass();
                if (TextUtils.isEmpty(string2) || vl1Var == null) {
                    return;
                }
                ((MediaBrowserServiceCompat) gv0Var.b).g.a(new nk(gv0Var, hy0Var2, string2, vl1Var, (byte) 2));
                return;
            case 6:
                Bundle bundle3 = data.getBundle(MediaBrowserProtocol.DATA_ROOT_HINTS);
                MediaSessionCompat.ensureClassLoader(bundle3);
                ((MediaBrowserServiceCompat) gv0Var.b).g.a(new ey0(data.getInt(MediaBrowserProtocol.DATA_CALLING_UID), data.getInt(MediaBrowserProtocol.DATA_CALLING_PID), gv0Var, new hy0(message.replyTo), bundle3, data.getString(MediaBrowserProtocol.DATA_PACKAGE_NAME)));
                return;
            case 7:
                ((MediaBrowserServiceCompat) gv0Var.b).g.a(new dy0(gv0Var, new hy0(message.replyTo), (byte) 1));
                return;
            case 8:
                Bundle bundle4 = data.getBundle(MediaBrowserProtocol.DATA_SEARCH_EXTRAS);
                MediaSessionCompat.ensureClassLoader(bundle4);
                String string3 = data.getString(MediaBrowserProtocol.DATA_SEARCH_QUERY);
                vl1 vl1Var2 = (vl1) data.getParcelable(MediaBrowserProtocol.DATA_RESULT_RECEIVER);
                hy0 hy0Var3 = new hy0(message.replyTo);
                gv0Var.getClass();
                if (TextUtils.isEmpty(string3) || vl1Var2 == null) {
                    return;
                }
                ((MediaBrowserServiceCompat) gv0Var.b).g.a(new fy0(gv0Var, hy0Var3, string3, bundle4, vl1Var2, (byte) 0));
                return;
            case 9:
                Bundle bundle5 = data.getBundle(MediaBrowserProtocol.DATA_CUSTOM_ACTION_EXTRAS);
                MediaSessionCompat.ensureClassLoader(bundle5);
                String string4 = data.getString(MediaBrowserProtocol.DATA_CUSTOM_ACTION);
                vl1 vl1Var3 = (vl1) data.getParcelable(MediaBrowserProtocol.DATA_RESULT_RECEIVER);
                hy0 hy0Var4 = new hy0(message.replyTo);
                gv0Var.getClass();
                if (TextUtils.isEmpty(string4) || vl1Var3 == null) {
                    return;
                }
                ((MediaBrowserServiceCompat) gv0Var.b).g.a(new fy0(gv0Var, hy0Var4, string4, bundle5, vl1Var3, (byte) 1));
                return;
            default:
                Log.w("MBServiceCompat", "Unhandled message: " + message + "\n  Service version: 2\n  Client version: " + message.arg1);
                return;
        }
    }

    @Override // android.os.Handler
    public final boolean sendMessageAtTime(Message message, long j) {
        Bundle data = message.getData();
        data.setClassLoader(MediaBrowserCompat.class.getClassLoader());
        data.putInt(MediaBrowserProtocol.DATA_CALLING_UID, Binder.getCallingUid());
        int callingPid = Binder.getCallingPid();
        if (callingPid > 0) {
            data.putInt(MediaBrowserProtocol.DATA_CALLING_PID, callingPid);
        } else if (!data.containsKey(MediaBrowserProtocol.DATA_CALLING_PID)) {
            data.putInt(MediaBrowserProtocol.DATA_CALLING_PID, -1);
        }
        return super.sendMessageAtTime(message, j);
    }
}
