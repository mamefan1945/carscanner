package androidx.media;

import defpackage.ta2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AudioAttributesImplBaseParcelizer {
    public static AudioAttributesImplBase read(ta2 ta2Var) {
        AudioAttributesImplBase audioAttributesImplBase = new AudioAttributesImplBase();
        audioAttributesImplBase.mUsage = ta2Var.f(audioAttributesImplBase.mUsage, 1);
        audioAttributesImplBase.mContentType = ta2Var.f(audioAttributesImplBase.mContentType, 2);
        audioAttributesImplBase.mFlags = ta2Var.f(audioAttributesImplBase.mFlags, 3);
        audioAttributesImplBase.mLegacyStream = ta2Var.f(audioAttributesImplBase.mLegacyStream, 4);
        return audioAttributesImplBase;
    }

    public static void write(AudioAttributesImplBase audioAttributesImplBase, ta2 ta2Var) {
        ta2Var.getClass();
        ta2Var.j(audioAttributesImplBase.mUsage, 1);
        ta2Var.j(audioAttributesImplBase.mContentType, 2);
        ta2Var.j(audioAttributesImplBase.mFlags, 3);
        ta2Var.j(audioAttributesImplBase.mLegacyStream, 4);
    }
}
