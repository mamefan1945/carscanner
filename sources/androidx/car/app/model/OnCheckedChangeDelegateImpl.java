package androidx.car.app.model;

import android.os.RemoteException;
import androidx.car.app.IOnDoneCallback;
import androidx.car.app.OnDoneCallback;
import defpackage.j32;
import defpackage.my1;
import defpackage.rk1;
import defpackage.yj;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public class OnCheckedChangeDelegateImpl implements OnCheckedChangeDelegate {
    private final IOnCheckedChangeListener mStub;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @yj
    public static class OnCheckedChangeListenerStub extends IOnCheckedChangeListener.Stub {
        private final j32 mListener;

        public OnCheckedChangeListenerStub(j32 j32Var) {
        }

        /* JADX INFO: Access modifiers changed from: private */
        public /* synthetic */ Object lambda$onCheckedChange$0(boolean z) {
            throw null;
        }

        @Override // androidx.car.app.model.IOnCheckedChangeListener
        public void onCheckedChange(final boolean z, IOnDoneCallback iOnDoneCallback) {
            androidx.car.app.utils.f.b(iOnDoneCallback, "onCheckedChange", new rk1() { // from class: androidx.car.app.model.d
                @Override // defpackage.rk1
                public final Object a() {
                    return this.a.lambda$onCheckedChange$0(z);
                }
            });
        }
    }

    private OnCheckedChangeDelegateImpl(j32 j32Var) {
        this.mStub = new OnCheckedChangeListenerStub(j32Var);
    }

    public static OnCheckedChangeDelegate create(j32 j32Var) {
        return new OnCheckedChangeDelegateImpl(j32Var);
    }

    @Override // androidx.car.app.model.OnCheckedChangeDelegate
    public void sendCheckedChange(boolean z, OnDoneCallback onDoneCallback) {
        try {
            IOnCheckedChangeListener iOnCheckedChangeListener = this.mStub;
            Objects.requireNonNull(iOnCheckedChangeListener);
            iOnCheckedChangeListener.onCheckedChange(z, androidx.car.app.utils.f.a(onDoneCallback));
        } catch (RemoteException e) {
            my1.m(e);
        }
    }

    private OnCheckedChangeDelegateImpl() {
        this.mStub = null;
    }
}
