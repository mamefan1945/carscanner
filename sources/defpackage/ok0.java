package defpackage;

import com.google.common.collect.ImmutableList;
import com.google.common.collect.ImmutableSet;
import com.google.common.collect.h;
import java.io.Serializable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ok0 extends c0 implements Serializable {
    public static final ok0 b = new ok0(ImmutableList.of());
    public static final ok0 c = new ok0(ImmutableList.of(ri1.c));
    public final transient ImmutableList a;

    public ok0(ImmutableList immutableList) {
        this.a = immutableList;
    }

    @Override // defpackage.c0
    public final ImmutableSet a() {
        ImmutableList immutableList = this.a;
        if (immutableList.isEmpty()) {
            return ImmutableSet.of();
        }
        ri1 ri1Var = ri1.c;
        return new h(immutableList, s21.c);
    }
}
