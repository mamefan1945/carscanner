package defpackage;

import android.view.View;
import android.view.ViewGroup;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zb2 extends pl1 implements Function2, nf0 {
    public byte b;
    public /* synthetic */ Object c;
    public final /* synthetic */ View d;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public zb2(View view, Continuation continuation) {
        super(continuation);
        this.d = view;
    }

    @Override // defpackage.nf0
    public final int a() {
        return 2;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        zb2 zb2Var = new zb2(this.d, continuation);
        zb2Var.c = obj;
        return zb2Var;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((zb2) e((ss1) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        Object obj2;
        Object obj3 = qt.COROUTINE_SUSPENDED;
        byte b = this.b;
        View view = this.d;
        if (b == 0) {
            d72.y(obj);
            ss1 ss1Var = (ss1) this.c;
            this.c = ss1Var;
            this.b = (byte) 1;
            ss1Var.b = view;
            ss1Var.a = (byte) 3;
            ss1Var.d = this;
            return obj3;
        }
        if (b == 1) {
            ss1 ss1Var2 = (ss1) this.c;
            d72.y(obj);
            if (view instanceof ViewGroup) {
                this.c = null;
                this.b = (byte) 2;
                ss1Var2.getClass();
                d52 d52Var = new d52(new v((ViewGroup) view, (byte) 10), xb2.INSTANCE);
                if (d52Var.c.hasNext()) {
                    ss1Var2.c = d52Var;
                    ss1Var2.a = (byte) 2;
                    ss1Var2.d = this;
                    obj2 = obj3;
                } else {
                    obj2 = w82.INSTANCE;
                }
                if (obj2 == obj3) {
                    return obj3;
                }
            }
        } else {
            if (b != 2) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(obj);
        }
        return w82.INSTANCE;
    }

    @Override // defpackage.je
    public final String toString() {
        if (this.a != null) {
            return super.toString();
        }
        pj1.a.getClass();
        return uj1.a(this);
    }
}
