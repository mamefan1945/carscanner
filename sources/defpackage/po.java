package defpackage;

import androidx.emoji2.text.flatbuffer.Utf8Old;
import com.google.common.collect.ImmutableList;
import com.google.common.collect.ImmutableMap;
import com.google.common.collect.ImmutableSet;
import com.google.common.collect.d;
import java.util.LinkedHashMap;
import java.util.function.Supplier;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class po implements Supplier {
    public final /* synthetic */ byte a;

    @Override // java.util.function.Supplier
    public final Object get() {
        switch (this.a) {
            case 0:
                return ImmutableSet.builder();
            case 1:
                return new ImmutableMap.Builder();
            case 2:
                return new LinkedHashMap();
            case 3:
                return ImmutableList.builder();
            case 4:
                ok0 ok0Var = ok0.b;
                return new d();
            default:
                ThreadLocal threadLocal = Utf8Old.b;
                return new y92();
        }
    }
}
