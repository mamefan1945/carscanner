package androidx.work.impl.utils;

import android.content.Context;
import android.os.PowerManager;
import androidx.work.Logger;
import defpackage.ge2;
import java.util.LinkedHashMap;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WakeLocks {
    public static final String a;

    static {
        String strTagWithPrefix = Logger.tagWithPrefix("WakeLocks");
        strTagWithPrefix.getClass();
        a = strTagWithPrefix;
    }

    public static final PowerManager.WakeLock a(Context context) {
        context.getClass();
        Object systemService = context.getApplicationContext().getSystemService("power");
        systemService.getClass();
        PowerManager.WakeLock wakeLockNewWakeLock = ((PowerManager) systemService).newWakeLock(1, "WorkManager: ProcessorForegroundLck");
        synchronized (ge2.INSTANCE) {
        }
        wakeLockNewWakeLock.getClass();
        return wakeLockNewWakeLock;
    }

    public static final void checkWakeLocks() {
        LinkedHashMap linkedHashMap = new LinkedHashMap();
        ge2 ge2Var = ge2.INSTANCE;
        synchronized (ge2Var) {
            ge2Var.getClass();
            linkedHashMap.putAll(ge2.a);
        }
        for (Map.Entry entry : linkedHashMap.entrySet()) {
            PowerManager.WakeLock wakeLock = (PowerManager.WakeLock) entry.getKey();
            String str = (String) entry.getValue();
            if (wakeLock != null && wakeLock.isHeld()) {
                Logger.get().warning(a, "WakeLock held for " + str);
            }
        }
    }
}
