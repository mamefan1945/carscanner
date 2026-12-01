package androidx.media;

import defpackage.ta2;
import defpackage.va2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AudioAttributesCompatParcelizer {
    public static AudioAttributesCompat read(ta2 ta2Var) {
        AudioAttributesCompat audioAttributesCompat = new AudioAttributesCompat();
        va2 va2VarH = audioAttributesCompat.mImpl;
        if (ta2Var.e(1)) {
            va2VarH = ta2Var.h();
        }
        audioAttributesCompat.mImpl = (AudioAttributesImpl) va2VarH;
        return audioAttributesCompat;
    }

    public static void write(AudioAttributesCompat audioAttributesCompat, ta2 ta2Var) {
        ta2Var.getClass();
        AudioAttributesImpl audioAttributesImpl = audioAttributesCompat.mImpl;
        ta2Var.i(1);
        ta2Var.l(audioAttributesImpl);
    }
}
