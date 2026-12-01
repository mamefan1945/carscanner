package androidx.media;

import android.media.AudioAttributes;
import android.media.AudioManager;
import android.os.Build;
import android.os.Handler;
import android.os.Looper;
import defpackage.b2;
import defpackage.cs;
import defpackage.e1;
import defpackage.jj1;
import defpackage.my1;
import defpackage.tb;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public class AudioFocusRequestCompat {
    public static final AudioAttributesCompat g = new AudioAttributesCompat.Builder().setUsage(1).build();
    public final int a;
    public final AudioManager.OnAudioFocusChangeListener b;
    public final Handler c;
    public final AudioAttributesCompat d;
    public final boolean e;
    public final Object f;

    public AudioFocusRequestCompat(int i, AudioManager.OnAudioFocusChangeListener onAudioFocusChangeListener, Handler handler, AudioAttributesCompat audioAttributesCompat, boolean z) {
        this.a = i;
        this.c = handler;
        this.d = audioAttributesCompat;
        this.e = z;
        int i2 = Build.VERSION.SDK_INT;
        if (i2 >= 26 || handler.getLooper() == Looper.getMainLooper()) {
            this.b = onAudioFocusChangeListener;
        } else {
            tb tbVar = new tb(onAudioFocusChangeListener, handler);
            this.b = tbVar;
            onAudioFocusChangeListener = tbVar;
        }
        if (i2 >= 26) {
            this.f = e1.g(i, audioAttributesCompat != null ? (AudioAttributes) audioAttributesCompat.unwrap() : null, z, onAudioFocusChangeListener, handler);
        } else {
            this.f = null;
        }
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof AudioFocusRequestCompat)) {
            return false;
        }
        AudioFocusRequestCompat audioFocusRequestCompat = (AudioFocusRequestCompat) obj;
        return this.a == audioFocusRequestCompat.a && this.e == audioFocusRequestCompat.e && Objects.equals(this.b, audioFocusRequestCompat.b) && Objects.equals(this.c, audioFocusRequestCompat.c) && Objects.equals(this.d, audioFocusRequestCompat.d);
    }

    public AudioAttributesCompat getAudioAttributesCompat() {
        return this.d;
    }

    public Handler getFocusChangeHandler() {
        return this.c;
    }

    public int getFocusGain() {
        return this.a;
    }

    public AudioManager.OnAudioFocusChangeListener getOnAudioFocusChangeListener() {
        return this.b;
    }

    public final int hashCode() {
        return Objects.hash(Integer.valueOf(this.a), this.b, this.c, this.d, Boolean.valueOf(this.e));
    }

    public boolean willPauseWhenDucked() {
        return this.e;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @Deprecated
    public static final class Builder {
        public int a;
        public AudioManager.OnAudioFocusChangeListener b;
        public Handler c;
        public AudioAttributesCompat d;
        public boolean e;

        public Builder(AudioFocusRequestCompat audioFocusRequestCompat) {
            this.d = AudioFocusRequestCompat.g;
            if (audioFocusRequestCompat == null) {
                jj1.h("AudioFocusRequestCompat to copy must not be null");
                throw null;
            }
            this.a = audioFocusRequestCompat.getFocusGain();
            this.b = audioFocusRequestCompat.getOnAudioFocusChangeListener();
            this.c = audioFocusRequestCompat.getFocusChangeHandler();
            this.d = audioFocusRequestCompat.getAudioAttributesCompat();
            this.e = audioFocusRequestCompat.willPauseWhenDucked();
        }

        public AudioFocusRequestCompat build() {
            if (this.b != null) {
                return new AudioFocusRequestCompat(this.a, this.b, this.c, this.d, this.e);
            }
            my1.k("Can't build an AudioFocusRequestCompat instance without a listener");
            return null;
        }

        public Builder setAudioAttributes(AudioAttributesCompat audioAttributesCompat) {
            if (audioAttributesCompat != null) {
                this.d = audioAttributesCompat;
                return this;
            }
            cs.h("Illegal null AudioAttributes");
            return null;
        }

        public Builder setFocusGain(int i) {
            if (i == 1 || i == 2 || i == 3 || i == 4) {
                this.a = i;
                return this;
            }
            jj1.h(b2.j(i, "Illegal audio focus gain type "));
            return null;
        }

        public Builder setOnAudioFocusChangeListener(AudioManager.OnAudioFocusChangeListener onAudioFocusChangeListener, Handler handler) {
            if (onAudioFocusChangeListener == null) {
                jj1.h("OnAudioFocusChangeListener must not be null");
                return null;
            }
            if (handler == null) {
                jj1.h("Handler must not be null");
                return null;
            }
            this.b = onAudioFocusChangeListener;
            this.c = handler;
            return this;
        }

        public Builder setWillPauseWhenDucked(boolean z) {
            this.e = z;
            return this;
        }

        public Builder setOnAudioFocusChangeListener(AudioManager.OnAudioFocusChangeListener onAudioFocusChangeListener) {
            return setOnAudioFocusChangeListener(onAudioFocusChangeListener, new Handler(Looper.getMainLooper()));
        }

        public Builder(int i) {
            this.d = AudioFocusRequestCompat.g;
            setFocusGain(i);
        }
    }
}
