package androidx.window.embedding;

import android.content.Context;
import android.os.Build;
import defpackage.tq0;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m extends tq0 implements Function0 {
    public final /* synthetic */ n b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public m(n nVar) {
        super(0);
        this.b = nVar;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() {
        n nVar = this.b;
        if (nVar.b == null) {
            return SplitController.SplitSupportStatus.SPLIT_UNAVAILABLE;
        }
        if (Build.VERSION.SDK_INT < 31) {
            return SplitController.SplitSupportStatus.SPLIT_AVAILABLE;
        }
        l lVar = l.INSTANCE;
        Context context = nVar.a;
        lVar.getClass();
        return l.a(context);
    }
}
