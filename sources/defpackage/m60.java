package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class m60 extends at {
    public static final /* synthetic */ int e = 0;
    public long b;
    public boolean c;
    public cb d;

    @Override // defpackage.at
    public final at H(int i) {
        uy1.b(1);
        return this;
    }

    public final void I(boolean z) {
        long j = this.b - (z ? 4294967296L : 1L);
        this.b = j;
        if (j <= 0 && this.c) {
            shutdown();
        }
    }

    public final void J(rz rzVar) {
        cb cbVar = this.d;
        if (cbVar == null) {
            cbVar = new cb();
            this.d = cbVar;
        }
        cbVar.addLast(rzVar);
    }

    public final void K(boolean z) {
        this.b = (z ? 4294967296L : 1L) + this.b;
        if (z) {
            return;
        }
        this.c = true;
    }

    public abstract long L();

    public final boolean M() {
        cb cbVar = this.d;
        if (cbVar == null) {
            return false;
        }
        rz rzVar = (rz) (cbVar.isEmpty() ? null : cbVar.removeFirst());
        if (rzVar == null) {
            return false;
        }
        rzVar.run();
        return true;
    }

    public abstract void shutdown();
}
