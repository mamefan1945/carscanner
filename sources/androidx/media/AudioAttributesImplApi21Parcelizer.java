package androidx.media;

import android.media.AudioAttributes;
import defpackage.ta2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AudioAttributesImplApi21Parcelizer {
    public static AudioAttributesImplApi21 read(ta2 ta2Var) {
        AudioAttributesImplApi21 audioAttributesImplApi21 = new AudioAttributesImplApi21();
        audioAttributesImplApi21.mAudioAttributes = (AudioAttributes) ta2Var.g(audioAttributesImplApi21.mAudioAttributes, 1);
        audioAttributesImplApi21.mLegacyStreamType = ta2Var.f(audioAttributesImplApi21.mLegacyStreamType, 2);
        return audioAttributesImplApi21;
    }

    public static void write(AudioAttributesImplApi21 audioAttributesImplApi21, ta2 ta2Var) {
        ta2Var.getClass();
        ta2Var.k(audioAttributesImplApi21.mAudioAttributes, 1);
        ta2Var.j(audioAttributesImplApi21.mLegacyStreamType, 2);
    }
}
