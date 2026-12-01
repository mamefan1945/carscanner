package defpackage;

import androidx.window.reflection.Consumer2;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u91 implements Consumer2 {
    public final w91 a;

    public u91(w91 w91Var) {
        this.a = w91Var;
    }

    @Override // androidx.window.reflection.Consumer2
    public final void accept(Object obj) {
        List list = (List) obj;
        list.getClass();
        this.a.invoke(list);
    }
}
