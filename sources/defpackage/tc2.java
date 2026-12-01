package defpackage;

import android.view.View;
import java.util.Comparator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tc2 implements Comparator {
    @Override // java.util.Comparator
    public final int compare(Object obj, Object obj2) {
        qc2 qc2Var = (qc2) ((View) obj).getLayoutParams();
        qc2 qc2Var2 = (qc2) ((View) obj2).getLayoutParams();
        boolean z = qc2Var.isDecor;
        if (z != qc2Var2.isDecor) {
            return z ? 1 : -1;
        }
        return qc2Var.c - qc2Var2.c;
    }
}
