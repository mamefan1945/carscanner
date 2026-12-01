package androidx.car.app.model;

import android.os.RemoteException;
import androidx.car.app.IOnDoneCallback;
import androidx.car.app.OnDoneCallback;
import defpackage.bl0;
import defpackage.cl0;
import defpackage.my1;
import defpackage.yj;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public class InputCallbackDelegateImpl implements cl0 {
    private final IInputCallback mCallback;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @yj
    public static class OnInputCallbackStub extends IInputCallback.Stub {
        private final bl0 mCallback;

        public OnInputCallbackStub(bl0 bl0Var) {
        }

        /* JADX INFO: Access modifiers changed from: private */
        public /* synthetic */ Object lambda$onInputSubmitted$0(String str) {
            throw null;
        }

        /* JADX INFO: Access modifiers changed from: private */
        public /* synthetic */ Object lambda$onInputTextChanged$1(String str) {
            throw null;
        }

        @Override // androidx.car.app.model.IInputCallback
        public void onInputSubmitted(String str, IOnDoneCallback iOnDoneCallback) {
            androidx.car.app.utils.f.b(iOnDoneCallback, "onInputSubmitted", new c(this, str, (byte) 1));
        }

        @Override // androidx.car.app.model.IInputCallback
        public void onInputTextChanged(String str, IOnDoneCallback iOnDoneCallback) {
            androidx.car.app.utils.f.b(iOnDoneCallback, "onInputTextChanged", new c(this, str, (byte) 0));
        }
    }

    private InputCallbackDelegateImpl(bl0 bl0Var) {
        this.mCallback = new OnInputCallbackStub(bl0Var);
    }

    public static cl0 create(bl0 bl0Var) {
        Objects.requireNonNull(bl0Var);
        throw new ClassCastException();
    }

    public void sendInputSubmitted(String str, OnDoneCallback onDoneCallback) {
        try {
            IInputCallback iInputCallback = this.mCallback;
            Objects.requireNonNull(iInputCallback);
            iInputCallback.onInputSubmitted(str, androidx.car.app.utils.f.a(onDoneCallback));
        } catch (RemoteException e) {
            my1.m(e);
        }
    }

    public void sendInputTextChanged(String str, OnDoneCallback onDoneCallback) {
        try {
            IInputCallback iInputCallback = this.mCallback;
            Objects.requireNonNull(iInputCallback);
            iInputCallback.onInputTextChanged(str, androidx.car.app.utils.f.a(onDoneCallback));
        } catch (RemoteException e) {
            my1.m(e);
        }
    }

    private InputCallbackDelegateImpl() {
        this.mCallback = null;
    }
}
