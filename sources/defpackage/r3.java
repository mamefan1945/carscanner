package defpackage;

import androidx.window.embedding.d;
import androidx.window.reflection.Consumer2;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r3 implements Consumer2 {
    public final ao a;
    public final d b;

    public r3(ao aoVar, d dVar) {
        this.a = aoVar;
        this.b = dVar;
    }

    @Override // androidx.window.reflection.Consumer2
    public final void accept(Object obj) {
        List list = (List) obj;
        list.getClass();
        this.a.c = this.b.i(list);
    }
}
