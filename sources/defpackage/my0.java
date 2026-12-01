package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class my0 extends ly0 {
    @Override // android.support.v4.media.session.j, android.support.v4.media.session.MediaControllerCompat.TransportControls
    public final void setPlaybackSpeed(float f) {
        if (f != qf.HUE_RED) {
            this.mControlsFwk.setPlaybackSpeed(f);
        } else {
            jj1.h("speed must not be zero");
        }
    }
}
