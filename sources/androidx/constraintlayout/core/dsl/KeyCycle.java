package androidx.constraintlayout.core.dsl;

import androidx.constraintlayout.core.motion.utils.TypedValues;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class KeyCycle extends KeyAttribute {
    public Wave r;
    public float s;
    public float t;
    public float u;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Wave {
        public static final Wave COS;
        public static final Wave REVERSE_SAW;
        public static final Wave SAW;
        public static final Wave SIN;
        public static final Wave SQUARE;
        public static final Wave TRIANGLE;
        public static final /* synthetic */ Wave[] a;

        static {
            Wave wave = new Wave("SIN", 0);
            SIN = wave;
            Wave wave2 = new Wave("SQUARE", 1);
            SQUARE = wave2;
            Wave wave3 = new Wave("TRIANGLE", 2);
            TRIANGLE = wave3;
            Wave wave4 = new Wave("SAW", 3);
            SAW = wave4;
            Wave wave5 = new Wave("REVERSE_SAW", 4);
            REVERSE_SAW = wave5;
            Wave wave6 = new Wave("COS", 5);
            COS = wave6;
            a = new Wave[]{wave, wave2, wave3, wave4, wave5, wave6};
        }

        public static Wave valueOf(String str) {
            return (Wave) Enum.valueOf(Wave.class, str);
        }

        public static Wave[] values() {
            return (Wave[]) a.clone();
        }
    }

    @Override // androidx.constraintlayout.core.dsl.KeyAttribute
    public final void attributesToString(StringBuilder sb) {
        super.attributesToString(sb);
        if (this.r != null) {
            sb.append("shape:'");
            sb.append(this.r);
            sb.append("',\n");
        }
        append(sb, TypedValues.CycleType.S_WAVE_PERIOD, this.s);
        append(sb, TypedValues.CycleType.S_WAVE_OFFSET, this.t);
        append(sb, TypedValues.CycleType.S_WAVE_PHASE, this.u);
    }

    public float getOffset() {
        return this.t;
    }

    public float getPeriod() {
        return this.s;
    }

    public float getPhase() {
        return this.u;
    }

    public Wave getShape() {
        return this.r;
    }

    public void setOffset(float f) {
        this.t = f;
    }

    public void setPeriod(float f) {
        this.s = f;
    }

    public void setPhase(float f) {
        this.u = f;
    }

    public void setShape(Wave wave) {
        this.r = wave;
    }
}
