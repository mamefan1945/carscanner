package androidx.lifecycle;

import androidx.arch.core.executor.ArchTaskExecutor;
import androidx.arch.core.internal.SafeIterableMap;
import defpackage.b2;
import defpackage.h2;
import defpackage.jj1;
import defpackage.jt0;
import defpackage.kt0;
import defpackage.my1;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class LiveData<T> {
    public static final Object k = new Object();
    public final Object a;
    public final SafeIterableMap b;
    public int c;
    public boolean d;
    public volatile Object e;
    public volatile Object f;
    public int g;
    public boolean h;
    public boolean i;
    public final h2 j;

    public LiveData() {
        this.a = new Object();
        this.b = new SafeIterableMap();
        this.c = 0;
        Object obj = k;
        this.f = obj;
        this.j = new h2(this, (byte) 11);
        this.e = obj;
        this.g = -1;
    }

    public static void a(String str) {
        if (ArchTaskExecutor.getInstance().isMainThread()) {
            return;
        }
        my1.k(b2.q("Cannot invoke ", str, " on a background thread"));
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final void b(kt0 kt0Var) {
        if (kt0Var.b) {
            if (!kt0Var.f()) {
                kt0Var.b(false);
                return;
            }
            int i = kt0Var.c;
            int i2 = this.g;
            if (i >= i2) {
                return;
            }
            kt0Var.c = i2;
            kt0Var.a.onChanged(this.e);
        }
    }

    public final void c(kt0 kt0Var) {
        if (this.h) {
            this.i = true;
            return;
        }
        this.h = true;
        do {
            this.i = false;
            if (kt0Var != null) {
                b(kt0Var);
                kt0Var = null;
            } else {
                SafeIterableMap<K, V>.IteratorWithAdditions iteratorWithAdditions = this.b.iteratorWithAdditions();
                while (iteratorWithAdditions.hasNext()) {
                    b((kt0) iteratorWithAdditions.next().getValue());
                    if (this.i) {
                        break;
                    }
                }
            }
        } while (this.i);
        this.h = false;
    }

    public T getValue() {
        T t = (T) this.e;
        if (t != k) {
            return t;
        }
        return null;
    }

    public boolean hasActiveObservers() {
        return this.c > 0;
    }

    public boolean hasObservers() {
        return this.b.size() > 0;
    }

    public boolean isInitialized() {
        return this.e != k;
    }

    public void observe(LifecycleOwner lifecycleOwner, Observer<? super T> observer) {
        a("observe");
        if (lifecycleOwner.getLifecycle().getCurrentState() == Lifecycle.State.DESTROYED) {
            return;
        }
        p pVar = new p(this, lifecycleOwner, observer);
        kt0 kt0Var = (kt0) this.b.putIfAbsent(observer, pVar);
        if (kt0Var != null && !kt0Var.e(lifecycleOwner)) {
            jj1.h("Cannot add the same observer with different lifecycles");
        } else {
            if (kt0Var != null) {
                return;
            }
            lifecycleOwner.getLifecycle().addObserver(pVar);
        }
    }

    public void observeForever(Observer<? super T> observer) {
        a("observeForever");
        jt0 jt0Var = new jt0(this, observer);
        kt0 kt0Var = (kt0) this.b.putIfAbsent(observer, jt0Var);
        if (kt0Var instanceof p) {
            jj1.h("Cannot add the same observer with different lifecycles");
        } else {
            if (kt0Var != null) {
                return;
            }
            jt0Var.b(true);
        }
    }

    public void postValue(T t) {
        boolean z;
        synchronized (this.a) {
            z = this.f == k;
            this.f = t;
        }
        if (z) {
            ArchTaskExecutor.getInstance().postToMainThread(this.j);
        }
    }

    public void removeObserver(Observer<? super T> observer) {
        a("removeObserver");
        kt0 kt0Var = (kt0) this.b.remove(observer);
        if (kt0Var == null) {
            return;
        }
        kt0Var.d();
        kt0Var.b(false);
    }

    public void removeObservers(LifecycleOwner lifecycleOwner) {
        a("removeObservers");
        for (Map.Entry entry : this.b) {
            if (((kt0) entry.getValue()).e(lifecycleOwner)) {
                removeObserver((Observer) entry.getKey());
            }
        }
    }

    public void setValue(T t) {
        a("setValue");
        this.g++;
        this.e = t;
        c(null);
    }

    public void onActive() {
    }

    public void onInactive() {
    }

    public LiveData(T t) {
        this.a = new Object();
        this.b = new SafeIterableMap();
        this.c = 0;
        this.f = k;
        this.j = new h2(this, (byte) 11);
        this.e = t;
        this.g = 0;
    }
}
