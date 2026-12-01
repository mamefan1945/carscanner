package androidx.room;

import defpackage.oh;
import defpackage.t2;
import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j extends IMultiInstanceInvalidationCallback.Stub {
    public final /* synthetic */ m a;

    public j(m mVar) {
        this.a = mVar;
    }

    @Override // androidx.room.IMultiInstanceInvalidationCallback.Stub, androidx.room.IMultiInstanceInvalidationCallback
    public final void onInvalidation(String[] strArr) {
        strArr.getClass();
        m mVar = this.a;
        oh.a(mVar.d, null, null, new t2((Object) strArr, (Object) mVar, (Continuation) null, (byte) 2), 3);
    }
}
