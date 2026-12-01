package androidx.car.app.media;

import android.os.RemoteException;
import defpackage.my1;
import defpackage.oj;
import defpackage.yj;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public class CarAudioCallbackDelegate {
    private final ICarAudioCallback mCallback;

    private CarAudioCallbackDelegate(oj ojVar) {
        this.mCallback = new CarAudioCallbackStub(ojVar);
    }

    public static CarAudioCallbackDelegate create(oj ojVar) {
        return new CarAudioCallbackDelegate(ojVar);
    }

    public void onStopRecording() {
        try {
            ICarAudioCallback iCarAudioCallback = this.mCallback;
            Objects.requireNonNull(iCarAudioCallback);
            iCarAudioCallback.onStopRecording();
        } catch (RemoteException e) {
            my1.m(e);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @yj
    public static class CarAudioCallbackStub extends ICarAudioCallback.Stub {
        private final oj mCarAudioCallback;

        public CarAudioCallbackStub(oj ojVar) {
        }

        @Override // androidx.car.app.media.ICarAudioCallback
        public void onStopRecording() {
            throw null;
        }

        public CarAudioCallbackStub() {
        }
    }

    private CarAudioCallbackDelegate() {
        this.mCallback = null;
    }
}
