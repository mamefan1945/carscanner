package defpackage;

import androidx.window.embedding.k;
import androidx.window.embedding.n;
import androidx.window.extensions.embedding.SplitInfo;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a40 extends tq0 implements Function1 {
    public final /* synthetic */ ao b;
    public final /* synthetic */ k c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public a40(ao aoVar, k kVar) {
        super(1);
        this.b = aoVar;
        this.c = kVar;
    }

    public final void b(List list) {
        list.getClass();
        ArrayList arrayList = new ArrayList();
        for (Object obj : list) {
            if (obj instanceof SplitInfo) {
                arrayList.add(obj);
            }
        }
        ArrayList arrayListD = this.c.b.d(arrayList);
        ao aoVar = this.b;
        aoVar.b = arrayListD;
        Iterator it = ((n) aoVar.d).c.iterator();
        while (it.hasNext()) {
            ((y70) it.next()).a(arrayListD);
        }
    }

    @Override // kotlin.jvm.functions.Function1
    public final /* bridge */ /* synthetic */ Object invoke(Object obj) {
        b((List) obj);
        return w82.INSTANCE;
    }
}
