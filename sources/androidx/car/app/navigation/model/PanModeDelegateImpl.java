package androidx.car.app.navigation.model;

import android.os.RemoteException;
import androidx.car.app.IOnDoneCallback;
import androidx.car.app.OnDoneCallback;
import androidx.car.app.utils.f;
import defpackage.aa1;
import defpackage.ba1;
import defpackage.my1;
import defpackage.rk1;
import defpackage.yj;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public class PanModeDelegateImpl implements aa1 {
    private final IPanModeListener mStub;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @yj
    public static class PanModeListenerStub extends IPanModeListener.Stub {
        private final ba1 mListener;

        public PanModeListenerStub(ba1 ba1Var) {
        }

        /* JADX INFO: Access modifiers changed from: private */
        public /* synthetic */ Object lambda$onPanModeChanged$0(boolean z) {
            throw null;
        }

        @Override // androidx.car.app.navigation.model.IPanModeListener
        public void onPanModeChanged(final boolean z, IOnDoneCallback iOnDoneCallback) {
            f.b(iOnDoneCallback, "onPanModeChanged", new rk1() { // from class: androidx.car.app.navigation.model.a
                @Override // defpackage.rk1
                public final Object a() {
                    return this.a.lambda$onPanModeChanged$0(z);
                }
            });
        }
    }

    private PanModeDelegateImpl(ba1 ba1Var) {
        this.mStub = new PanModeListenerStub(ba1Var);
    }

    public static aa1 create(ba1 ba1Var) {
        return new PanModeDelegateImpl(ba1Var);
    }

    public void sendPanModeChanged(boolean z, OnDoneCallback onDoneCallback) {
        try {
            IPanModeListener iPanModeListener = this.mStub;
            Objects.requireNonNull(iPanModeListener);
            iPanModeListener.onPanModeChanged(z, f.a(onDoneCallback));
        } catch (RemoteException e) {
            my1.m(e);
        }
    }

    private PanModeDelegateImpl() {
        this.mStub = null;
    }
}
