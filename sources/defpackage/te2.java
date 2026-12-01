package defpackage;

import androidx.window.area.a;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class te2 extends tq0 implements Function0 {
    public final /* synthetic */ a b;
    public final /* synthetic */ x30 c;
    public final /* synthetic */ ue2 d;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public te2(a aVar, x30 x30Var, ue2 ue2Var) {
        super(0);
        this.b = aVar;
        this.c = x30Var;
        this.d = ue2Var;
    }

    public final void b() {
        a aVar = this.b;
        aVar.c.removeRearDisplayStatusListener(this.c);
        aVar.c.removeRearDisplayPresentationStatusListener(this.d);
    }

    @Override // kotlin.jvm.functions.Function0
    public final /* bridge */ /* synthetic */ Object invoke() {
        b();
        return w82.INSTANCE;
    }
}
