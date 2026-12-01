package androidx.lifecycle;

import defpackage.bc2;
import java.io.Closeable;
import java.util.Arrays;
import java.util.Iterator;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ViewModel {
    public final bc2 a;

    public ViewModel(CoroutineScope coroutineScope, AutoCloseable... autoCloseableArr) {
        coroutineScope.getClass();
        autoCloseableArr.getClass();
        this.a = new bc2(coroutineScope, (AutoCloseable[]) Arrays.copyOf(autoCloseableArr, autoCloseableArr.length));
    }

    public final void a() {
        bc2 bc2Var = this.a;
        if (bc2Var != null && !bc2Var.d) {
            bc2Var.d = true;
            synchronized (bc2Var.a) {
                try {
                    Iterator it = bc2Var.b.values().iterator();
                    while (it.hasNext()) {
                        bc2.b((AutoCloseable) it.next());
                    }
                    Iterator it2 = bc2Var.c.iterator();
                    while (it2.hasNext()) {
                        bc2.b((AutoCloseable) it2.next());
                    }
                    bc2Var.c.clear();
                } catch (Throwable th) {
                    throw th;
                }
            }
        }
        onCleared();
    }

    public void addCloseable(AutoCloseable autoCloseable) {
        autoCloseable.getClass();
        bc2 bc2Var = this.a;
        if (bc2Var != null) {
            if (bc2Var.d) {
                bc2.b(autoCloseable);
                return;
            }
            synchronized (bc2Var.a) {
                bc2Var.c.add(autoCloseable);
            }
        }
    }

    public final <T extends AutoCloseable> T getCloseable(String str) {
        T t;
        str.getClass();
        bc2 bc2Var = this.a;
        if (bc2Var == null) {
            return null;
        }
        synchronized (bc2Var.a) {
            t = (T) bc2Var.b.get(str);
        }
        return t;
    }

    public void onCleared() {
    }

    public ViewModel(CoroutineScope coroutineScope) {
        coroutineScope.getClass();
        this.a = new bc2(coroutineScope);
    }

    public ViewModel(AutoCloseable... autoCloseableArr) {
        autoCloseableArr.getClass();
        this.a = new bc2((AutoCloseable[]) Arrays.copyOf(autoCloseableArr, autoCloseableArr.length));
    }

    public ViewModel() {
        this.a = new bc2();
    }

    public final void addCloseable(String str, AutoCloseable autoCloseable) {
        str.getClass();
        autoCloseable.getClass();
        bc2 bc2Var = this.a;
        if (bc2Var != null) {
            bc2Var.a(str, autoCloseable);
        }
    }

    public /* synthetic */ ViewModel(Closeable... closeableArr) {
        closeableArr.getClass();
        this.a = new bc2((AutoCloseable[]) Arrays.copyOf(closeableArr, closeableArr.length));
    }

    public void addCloseable(Closeable closeable) {
        closeable.getClass();
        bc2 bc2Var = this.a;
        if (bc2Var != null) {
            if (bc2Var.d) {
                bc2.b(closeable);
                return;
            }
            synchronized (bc2Var.a) {
                bc2Var.c.add(closeable);
            }
        }
    }
}
