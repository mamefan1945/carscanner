package defpackage;

import android.content.Context;
import androidx.recyclerview.widget.RecyclerView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class uw0 extends lw1 {
    public final /* synthetic */ int a;
    public final /* synthetic */ zw0 b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public uw0(zw0 zw0Var, Context context, int i, int i2) {
        super(context, i, false);
        this.b = zw0Var;
        this.a = i2;
    }

    @Override // androidx.recyclerview.widget.LinearLayoutManager
    public final void calculateExtraLayoutSpace(RecyclerView.State state, int[] iArr) {
        zw0 zw0Var = this.b;
        RecyclerView recyclerView = zw0Var.i;
        if (this.a == 0) {
            iArr[0] = recyclerView.getWidth();
            iArr[1] = zw0Var.i.getWidth();
        } else {
            iArr[0] = recyclerView.getHeight();
            iArr[1] = zw0Var.i.getHeight();
        }
    }
}
