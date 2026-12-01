package androidx.constraintlayout.core.state.helpers;

import androidx.constraintlayout.core.state.ConstraintReference;
import androidx.constraintlayout.core.state.HelperReference;
import androidx.constraintlayout.core.state.State;
import defpackage.qf;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ChainReference extends HelperReference {
    public HashMap O;
    public HashMap P;
    protected float mBias;

    @Deprecated
    protected HashMap<String, Float> mMapPostMargin;

    @Deprecated
    protected HashMap<String, Float> mMapPreMargin;

    @Deprecated
    protected HashMap<String, Float> mMapWeights;
    protected State.Chain mStyle;

    public ChainReference(State state, State.Helper helper) {
        super(state, helper);
        this.mBias = 0.5f;
        this.mMapWeights = new HashMap<>();
        this.mMapPreMargin = new HashMap<>();
        this.mMapPostMargin = new HashMap<>();
        this.mStyle = State.Chain.SPREAD;
    }

    public void addChainElement(Object obj, float f, float f2, float f3, float f4, float f5) {
        super.add(obj);
        String string = obj.toString();
        if (!Float.isNaN(f)) {
            this.mMapWeights.put(string, Float.valueOf(f));
        }
        if (!Float.isNaN(f2)) {
            this.mMapPreMargin.put(string, Float.valueOf(f2));
        }
        if (!Float.isNaN(f3)) {
            this.mMapPostMargin.put(string, Float.valueOf(f3));
        }
        if (!Float.isNaN(f4)) {
            HashMap map = this.O;
            if (map == null) {
                map = new HashMap();
                this.O = map;
            }
            map.put(string, Float.valueOf(f4));
        }
        if (Float.isNaN(f5)) {
            return;
        }
        HashMap map2 = this.P;
        if (map2 == null) {
            map2 = new HashMap();
            this.P = map2;
        }
        map2.put(string, Float.valueOf(f5));
    }

    @Override // androidx.constraintlayout.core.state.ConstraintReference
    public final ConstraintReference bias(float f) {
        this.mBias = f;
        return this;
    }

    public final void c(float f) {
        this.mBias = f;
    }

    public final float d(String str) {
        HashMap map = this.P;
        return (map == null || !map.containsKey(str)) ? qf.HUE_RED : ((Float) this.P.get(str)).floatValue();
    }

    public final float e(String str) {
        HashMap map = this.O;
        return (map == null || !map.containsKey(str)) ? qf.HUE_RED : ((Float) this.O.get(str)).floatValue();
    }

    public float getBias() {
        return this.mBias;
    }

    public float getPostMargin(String str) {
        return this.mMapPostMargin.containsKey(str) ? this.mMapPostMargin.get(str).floatValue() : qf.HUE_RED;
    }

    public float getPreMargin(String str) {
        return this.mMapPreMargin.containsKey(str) ? this.mMapPreMargin.get(str).floatValue() : qf.HUE_RED;
    }

    public State.Chain getStyle() {
        return State.Chain.SPREAD;
    }

    public float getWeight(String str) {
        if (this.mMapWeights.containsKey(str)) {
            return this.mMapWeights.get(str).floatValue();
        }
        return -1.0f;
    }

    public ChainReference style(State.Chain chain) {
        this.mStyle = chain;
        return this;
    }

    public void addChainElement(String str, float f, float f2, float f3) {
        addChainElement(str, f, f2, f3, qf.HUE_RED, qf.HUE_RED);
    }
}
