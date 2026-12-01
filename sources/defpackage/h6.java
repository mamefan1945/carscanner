package defpackage;

import android.os.Bundle;
import androidx.room.AmbiguousColumnResolver;
import java.util.Collection;
import java.util.Iterator;
import java.util.List;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class h6 implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ oj1 b;

    public /* synthetic */ h6(oj1 oj1Var, byte b) {
        this.a = b;
        this.b = oj1Var;
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        byte b = this.a;
        int i = 0;
        oj1 oj1Var = this.b;
        switch (b) {
            case 0:
                List<i6> list = (List) obj;
                AmbiguousColumnResolver ambiguousColumnResolver = AmbiguousColumnResolver.INSTANCE;
                list.getClass();
                l6.Companion.getClass();
                int size = 0;
                for (i6 i6Var : list) {
                    dm0 dm0Var = i6Var.a;
                    size += ((dm0Var.b - dm0Var.a) + 1) - i6Var.b.size();
                }
                Iterator it = list.iterator();
                if (!it.hasNext()) {
                    kq0.p();
                    return null;
                }
                int i2 = ((i6) it.next()).a.a;
                while (it.hasNext()) {
                    int i3 = ((i6) it.next()).a.a;
                    if (i2 > i3) {
                        i2 = i3;
                    }
                }
                Iterator it2 = list.iterator();
                if (!it2.hasNext()) {
                    kq0.p();
                    return null;
                }
                int i4 = ((i6) it2.next()).a.b;
                while (it2.hasNext()) {
                    int i5 = ((i6) it2.next()).a.b;
                    if (i4 < i5) {
                        i4 = i5;
                    }
                }
                dm0 dm0Var2 = new dm0(i2, i4, 1);
                if (!(dm0Var2 instanceof Collection) || !((Collection) dm0Var2).isEmpty()) {
                    Iterator it3 = dm0Var2.iterator();
                    int i6 = 0;
                    while (((bm0) it3).c) {
                        int iNextInt = ((yl0) it3).nextInt();
                        Iterator it4 = list.iterator();
                        int i7 = 0;
                        while (it4.hasNext()) {
                            dm0 dm0Var3 = ((i6) it4.next()).a;
                            if (dm0Var3.a <= iNextInt && iNextInt <= dm0Var3.b) {
                                i7++;
                            }
                            if (i7 > 1) {
                                i6++;
                                if (i6 >= 0) {
                                    break;
                                }
                                throw new ArithmeticException("Count overflow has happened.");
                            }
                        }
                    }
                    i = i6;
                }
                l6 l6Var = new l6(list, size, i);
                l6 l6Var2 = (l6) oj1Var.element;
                l6Var2.getClass();
                int iH = im0.h(i, l6Var2.c);
                if (iH == 0) {
                    iH = im0.h(size, l6Var2.b);
                }
                if (iH < 0) {
                    oj1Var.element = l6Var;
                }
                return w82.INSTANCE;
            default:
                String str = (String) obj;
                str.getClass();
                Object obj2 = oj1Var.element;
                return Boolean.valueOf(obj2 == null || !((Bundle) obj2).containsKey(str));
        }
    }
}
