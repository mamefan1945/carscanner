package defpackage;

import androidx.window.area.a;
import androidx.window.extensions.area.ExtensionWindowAreaStatus;
import androidx.window.extensions.core.util.function.Consumer;
import androidx.window.reflection.Consumer2;
import java.util.Collection;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ve2 extends b02 implements Function2 {
    public boolean e;
    public /* synthetic */ Object f;
    public final /* synthetic */ a g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ve2(a aVar, Continuation continuation) {
        super(2, continuation);
        this.g = aVar;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        ve2 ve2Var = new ve2(this.g, continuation);
        ve2Var.f = obj;
        return ve2Var;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((ve2) e((ae1) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Type inference failed for: r4v0, types: [ue2] */
    @Override // defpackage.je
    public final Object k(Object obj) {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        byte b = 1;
        if (!z) {
            d72.y(obj);
            final ae1 ae1Var = (ae1) this.f;
            final a aVar = this.g;
            x30 x30Var = new x30(aVar, ae1Var, b);
            ?? r4 = new Consumer2() { // from class: ue2
                @Override // androidx.window.reflection.Consumer2
                public final void accept(Object obj2) {
                    a aVar2 = aVar;
                    ae1 ae1Var2 = ae1Var;
                    ne2 ne2Var = a.Companion;
                    aVar2.d((ExtensionWindowAreaStatus) obj2);
                    ae1Var2.getClass();
                    Collection collectionValues = aVar2.h.values();
                    collectionValues.getClass();
                    ae1Var2.j(uo.X(collectionValues));
                }
            };
            aVar.c.addRearDisplayStatusListener(x30Var);
            aVar.c.addRearDisplayPresentationStatusListener((Consumer) r4);
            te2 te2Var = new te2(aVar, x30Var, r4);
            this.e = true;
            if (zd1.a(ae1Var, te2Var, this) == qtVar) {
                return qtVar;
            }
        } else {
            if (!z) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(obj);
        }
        return w82.INSTANCE;
    }
}
