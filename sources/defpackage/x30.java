package defpackage;

import androidx.window.area.a;
import androidx.window.embedding.k;
import androidx.window.embedding.n;
import androidx.window.reflection.Consumer2;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class x30 implements Consumer2 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;

    public /* synthetic */ x30(Object obj, Object obj2, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
    }

    @Override // androidx.window.reflection.Consumer2
    public final void accept(Object obj) {
        switch (this.a) {
            case 0:
                ao aoVar = (ao) this.b;
                k kVar = (k) this.c;
                List list = (List) obj;
                list.getClass();
                ArrayList arrayListD = kVar.b.d(list);
                aoVar.b = arrayListD;
                Iterator it = ((n) aoVar.d).c.iterator();
                while (it.hasNext()) {
                    ((y70) it.next()).a(arrayListD);
                }
                break;
            default:
                a aVar = (a) this.b;
                ae1 ae1Var = (ae1) this.c;
                int iIntValue = ((Integer) obj).intValue();
                ne2 ne2Var = a.Companion;
                aVar.c(iIntValue);
                ae1Var.getClass();
                Collection collectionValues = aVar.h.values();
                collectionValues.getClass();
                ae1Var.j(uo.X(collectionValues));
                break;
        }
    }
}
