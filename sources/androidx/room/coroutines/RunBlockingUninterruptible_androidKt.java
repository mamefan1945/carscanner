package androidx.room.coroutines;

import defpackage.ph;
import defpackage.un1;
import kotlin.coroutines.h;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RunBlockingUninterruptible_androidKt {
    public static final Object a(Function2 function2) {
        Thread.interrupted();
        return ph.a(h.INSTANCE, new un1(function2, null));
    }
}
