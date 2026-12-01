package defpackage;

import java.util.Arrays;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.List;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bc2 {
    public final rc a;
    public final LinkedHashMap b;
    public final LinkedHashSet c;
    public volatile boolean d;

    public bc2(CoroutineScope coroutineScope, AutoCloseable... autoCloseableArr) {
        this.a = new rc((byte) 15);
        this.b = new LinkedHashMap();
        LinkedHashSet linkedHashSet = new LinkedHashSet();
        this.c = linkedHashSet;
        a("androidx.lifecycle.viewmodel.internal.ViewModelCoroutineScope.JOB_KEY", new bo(coroutineScope));
        List listAsList = Arrays.asList(autoCloseableArr);
        listAsList.getClass();
        linkedHashSet.addAll(listAsList);
    }

    public static void b(AutoCloseable autoCloseable) {
        if (autoCloseable != null) {
            try {
                b2.x(autoCloseable);
            } catch (Exception e) {
                my1.m(e);
            }
        }
    }

    public final void a(String str, AutoCloseable autoCloseable) {
        AutoCloseable autoCloseable2;
        if (this.d) {
            b(autoCloseable);
            return;
        }
        synchronized (this.a) {
            autoCloseable2 = (AutoCloseable) this.b.put(str, autoCloseable);
        }
        b(autoCloseable2);
    }

    public bc2(CoroutineScope coroutineScope) {
        this.a = new rc((byte) 15);
        this.b = new LinkedHashMap();
        this.c = new LinkedHashSet();
        a("androidx.lifecycle.viewmodel.internal.ViewModelCoroutineScope.JOB_KEY", new bo(coroutineScope));
    }

    public bc2(AutoCloseable... autoCloseableArr) {
        this.a = new rc((byte) 15);
        this.b = new LinkedHashMap();
        LinkedHashSet linkedHashSet = new LinkedHashSet();
        this.c = linkedHashSet;
        List listAsList = Arrays.asList(autoCloseableArr);
        listAsList.getClass();
        linkedHashSet.addAll(listAsList);
    }

    public bc2() {
        this.a = new rc((byte) 15);
        this.b = new LinkedHashMap();
        this.c = new LinkedHashSet();
    }
}
