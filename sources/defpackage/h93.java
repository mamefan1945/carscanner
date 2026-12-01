package defpackage;

import android.os.SystemClock;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class h93 implements Runnable {
    public final long a;
    public final long b;
    public final boolean c;
    public final /* synthetic */ la3 d;

    public h93(la3 la3Var, boolean z) {
        Objects.requireNonNull(la3Var);
        this.d = la3Var;
        ((jg0) la3Var.zza).getClass();
        this.a = System.currentTimeMillis();
        ((jg0) la3Var.zza).getClass();
        this.b = SystemClock.elapsedRealtime();
        this.c = z;
    }

    public abstract void a();

    @Override // java.lang.Runnable
    public final void run() {
        la3 la3Var = this.d;
        if (la3Var.c) {
            b();
            return;
        }
        try {
            a();
        } catch (Exception e) {
            la3Var.b(e, false, this.c);
            b();
        }
    }

    public void b() {
    }
}
