package defpackage;

import java.util.LinkedHashMap;
import java.util.concurrent.locks.ReentrantLock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a70 {
    public static final z60 Companion = new z60();
    public static final LinkedHashMap c = new LinkedHashMap();
    public final ReentrantLock a;
    public final g9 b;

    public a70(String str, boolean z) {
        ReentrantLock reentrantLock;
        str.getClass();
        synchronized (Companion) {
            try {
                LinkedHashMap linkedHashMap = c;
                Object reentrantLock2 = linkedHashMap.get(str);
                if (reentrantLock2 == null) {
                    reentrantLock2 = new ReentrantLock();
                    linkedHashMap.put(str, reentrantLock2);
                }
                reentrantLock = (ReentrantLock) reentrantLock2;
            } catch (Throwable th) {
                throw th;
            }
        }
        this.a = reentrantLock;
        this.b = z ? new g9(str) : null;
    }
}
