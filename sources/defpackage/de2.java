package defpackage;

import android.media.VolumeProvider;
import androidx.media.VolumeProviderCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class de2 extends VolumeProvider {
    public final /* synthetic */ VolumeProviderCompat a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public de2(VolumeProviderCompat volumeProviderCompat, int i, int i2, int i3) {
        super(i, i2, i3);
        this.a = volumeProviderCompat;
    }

    @Override // android.media.VolumeProvider
    public final void onAdjustVolume(int i) {
        this.a.onAdjustVolume(i);
    }

    @Override // android.media.VolumeProvider
    public final void onSetVolumeTo(int i) {
        this.a.onSetVolumeTo(i);
    }
}
