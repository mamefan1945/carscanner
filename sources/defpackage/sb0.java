package defpackage;

import androidx.core.util.Consumer;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sb0 implements Consumer {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ sb0(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // androidx.core.util.Consumer
    public final void accept(Object obj) {
        switch (this.a) {
            case 0:
                tb0 tb0Var = (tb0) obj;
                if (tb0Var == null) {
                    tb0Var = new tb0(-3);
                }
                ((g9) this.b).y(tb0Var);
                return;
            default:
                tb0 tb0Var2 = (tb0) obj;
                synchronized (ub0.c) {
                    try {
                        qv1 qv1Var = ub0.d;
                        ArrayList arrayList = (ArrayList) qv1Var.get((String) this.b);
                        if (arrayList == null) {
                            return;
                        }
                        qv1Var.remove((String) this.b);
                        for (int i = 0; i < arrayList.size(); i++) {
                            ((Consumer) arrayList.get(i)).accept(tb0Var2);
                        }
                        return;
                    } catch (Throwable th) {
                        throw th;
                    }
                }
        }
    }
}
