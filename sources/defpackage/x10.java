package defpackage;

import android.util.FloatProperty;
import androidx.dynamicanimation.animation.FloatPropertyCompat;
import androidx.dynamicanimation.animation.FloatValueHolder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x10 extends FloatPropertyCompat {
    public final /* synthetic */ byte a = 0;
    public final /* synthetic */ Object b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public x10(FloatValueHolder floatValueHolder) {
        super("FloatValueHolder");
        this.b = floatValueHolder;
    }

    @Override // androidx.dynamicanimation.animation.FloatPropertyCompat
    public final float getValue(Object obj) {
        byte b = this.a;
        Object obj2 = this.b;
        switch (b) {
            case 0:
                return ((FloatValueHolder) obj2).getValue();
            default:
                return ((Float) ((FloatProperty) obj2).get(obj)).floatValue();
        }
    }

    @Override // androidx.dynamicanimation.animation.FloatPropertyCompat
    public final void setValue(Object obj, float f) {
        byte b = this.a;
        Object obj2 = this.b;
        switch (b) {
            case 0:
                ((FloatValueHolder) obj2).setValue(f);
                break;
            default:
                ((FloatProperty) obj2).setValue(obj, f);
                break;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public x10(String str, FloatProperty floatProperty) {
        super(str);
        this.b = floatProperty;
    }
}
