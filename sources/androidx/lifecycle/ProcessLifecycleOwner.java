package androidx.lifecycle;

import android.os.Handler;
import defpackage.k11;
import defpackage.k2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ProcessLifecycleOwner implements LifecycleOwner {
    public static final long TIMEOUT_MS = 700;
    public int a;
    public int b;
    public Handler e;
    public static final Companion Companion = new Companion(0);
    public static final ProcessLifecycleOwner i = new ProcessLifecycleOwner();
    public boolean c = true;
    public boolean d = true;
    public final LifecycleRegistry f = new LifecycleRegistry(this);
    public final k2 g = new k2(this, 21);
    public final k11 h = new k11(this, 3);

    private ProcessLifecycleOwner() {
    }

    public static final LifecycleOwner get() {
        return Companion.get();
    }

    public final void a() {
        int i2 = this.b + 1;
        this.b = i2;
        if (i2 == 1) {
            if (this.c) {
                this.f.handleLifecycleEvent(Lifecycle.Event.ON_RESUME);
                this.c = false;
            } else {
                Handler handler = this.e;
                handler.getClass();
                handler.removeCallbacks(this.g);
            }
        }
    }

    @Override // androidx.lifecycle.LifecycleOwner
    public Lifecycle getLifecycle() {
        return this.f;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final LifecycleOwner get() {
            return ProcessLifecycleOwner.i;
        }

        private Companion() {
        }
    }
}
