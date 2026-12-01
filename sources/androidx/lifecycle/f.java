package androidx.lifecycle;

import defpackage.bx;
import defpackage.jj1;
import defpackage.tp;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f implements n {
    public final bx a;
    public final n b;

    public f(bx bxVar, n nVar) {
        this.a = bxVar;
        this.b = nVar;
    }

    @Override // androidx.lifecycle.n
    public final void i(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        int i = e.$EnumSwitchMapping$0[event.ordinal()];
        bx bxVar = this.a;
        switch (i) {
            case 1:
                bxVar.c(lifecycleOwner);
                break;
            case 2:
                bxVar.onStart(lifecycleOwner);
                break;
            case 3:
                bxVar.a(lifecycleOwner);
                break;
            case 4:
                bxVar.l(lifecycleOwner);
                break;
            case 5:
                bxVar.onStop(lifecycleOwner);
                break;
            case 6:
                bxVar.onDestroy(lifecycleOwner);
                break;
            case 7:
                jj1.h("ON_ANY must not been send by anybody");
                return;
            default:
                throw new tp();
        }
        n nVar = this.b;
        if (nVar != null) {
            nVar.i(lifecycleOwner, event);
        }
    }
}
