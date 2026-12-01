package androidx.media;

import android.media.AudioAttributes;
import defpackage.ta2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AudioAttributesImplApi26Parcelizer {
    public static AudioAttributesImplApi26 read(ta2 ta2Var) {
        AudioAttributesImplApi26 audioAttributesImplApi26 = new AudioAttributesImplApi26();
        audioAttributesImplApi26.mAudioAttributes = (AudioAttributes) ta2Var.g(audioAttributesImplApi26.mAudioAttributes, 1);
        audioAttributesImplApi26.mLegacyStreamType = ta2Var.f(audioAttributesImplApi26.mLegacyStreamType, 2);
        return audioAttributesImplApi26;
    }

    public static void write(AudioAttributesImplApi26 audioAttributesImplApi26, ta2 ta2Var) {
        ta2Var.getClass();
        ta2Var.k(audioAttributesImplApi26.mAudioAttributes, 1);
        ta2Var.j(audioAttributesImplApi26.mLegacyStreamType, 2);
    }
}
