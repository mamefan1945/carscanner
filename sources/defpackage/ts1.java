package defpackage;

import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import kotlin.jvm.functions.Function1;
import kotlin.sequences.Sequence;

/* JADX INFO: loaded from: classes.dex */
public abstract class ts1 extends us1 {
    public static Sequence F(Iterator it) {
        it.getClass();
        return new fr(new cp(it, (byte) 1));
    }

    public static Sequence G(Object obj, Function1 function1) {
        function1.getClass();
        return obj == null ? a50.INSTANCE : new zx(new ob(obj, (byte) 18), function1);
    }

    public static List H(Sequence sequence) {
        sequence.getClass();
        Iterator it = sequence.iterator();
        if (!it.hasNext()) {
            return y40.INSTANCE;
        }
        Object next = it.next();
        if (!it.hasNext()) {
            return vo.h(next);
        }
        ArrayList arrayList = new ArrayList();
        arrayList.add(next);
        while (it.hasNext()) {
            arrayList.add(it.next());
        }
        return arrayList;
    }
}
