package androidx.work;

import defpackage.z91;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class DataKt {
    public static final Data workDataOf(z91... z91VarArr) {
        z91VarArr.getClass();
        Data.Builder builder = new Data.Builder();
        for (z91 z91Var : z91VarArr) {
            builder.put((String) z91Var.a, z91Var.b);
        }
        return builder.build();
    }
}
