package defpackage;

import android.os.Bundle;
import androidx.lifecycle.Lifecycle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sq1 {
    public final tq1 a;
    public final ob b;
    public final qc c = new qc((byte) 15);
    public final j21 d;
    public boolean e;
    public Bundle f;
    public boolean g;
    public boolean h;

    public sq1(tq1 tq1Var, ob obVar) {
        this.a = tq1Var;
        this.b = obVar;
        long[] jArr = wq1.EmptyGroup;
        this.d = new j21();
        this.h = true;
    }

    public final void a() {
        tq1 tq1Var = this.a;
        if (tq1Var.getLifecycle().getCurrentState() != Lifecycle.State.INITIALIZED) {
            my1.k("Restarter must be created only during owner's initialization stage");
        } else {
            if (this.e) {
                my1.k("SavedStateRegistry was already attached.");
                return;
            }
            this.b.invoke();
            tq1Var.getLifecycle().addObserver(new fd0(this, (byte) 3));
            this.e = true;
        }
    }
}
