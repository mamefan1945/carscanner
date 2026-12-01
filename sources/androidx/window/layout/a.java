package androidx.window.layout;

import android.graphics.Rect;
import defpackage.im0;
import defpackage.jj1;
import defpackage.qh0;
import defpackage.sh0;
import defpackage.ug;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a implements FoldingFeature {
    public static final qh0 Companion = new qh0();
    public final ug a;
    public final sh0 b;
    public final FoldingFeature.State c;

    public a(ug ugVar, sh0 sh0Var, FoldingFeature.State state) {
        state.getClass();
        this.a = ugVar;
        this.b = sh0Var;
        this.c = state;
        Companion.getClass();
        if (ugVar.b() == 0 && ugVar.a() == 0) {
            jj1.h("Bounds must be non zero");
            throw null;
        }
        if (ugVar.a == 0 || ugVar.b == 0) {
            return;
        }
        jj1.h("Bounding rectangle must start at the top or left window edge for folding features");
        throw null;
    }

    @Override // androidx.window.layout.FoldingFeature
    public final boolean a() {
        sh0.Companion.getClass();
        sh0 sh0Var = sh0.c;
        sh0 sh0Var2 = this.b;
        if (sh0Var2 != sh0Var) {
            return sh0Var2 == sh0.b && im0.c(this.c, FoldingFeature.State.HALF_OPENED);
        }
        return true;
    }

    @Override // androidx.window.layout.FoldingFeature
    public final FoldingFeature.Orientation b() {
        ug ugVar = this.a;
        return ugVar.b() > ugVar.a() ? FoldingFeature.Orientation.HORIZONTAL : FoldingFeature.Orientation.VERTICAL;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (a.class.equals(obj != null ? obj.getClass() : null)) {
            obj.getClass();
            a aVar = (a) obj;
            if (this.a.equals(aVar.a) && this.b == aVar.b && im0.c(this.c, aVar.c)) {
                return true;
            }
        }
        return false;
    }

    @Override // androidx.window.layout.DisplayFeature
    public final Rect getBounds() {
        ug ugVar = this.a;
        return new Rect(ugVar.a, ugVar.b, ugVar.c, ugVar.d);
    }

    public final int hashCode() {
        return this.c.hashCode() + ((this.b.hashCode() + (this.a.hashCode() * 31)) * 31);
    }

    public final String toString() {
        return a.class.getSimpleName() + " { " + this.a + ", type=" + this.b + ", state=" + this.c + " }";
    }
}
