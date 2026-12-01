package com.google.crypto.tink.internal;

import com.google.crypto.tink.Key;
import defpackage.cs;
import defpackage.gi0;
import defpackage.my1;
import defpackage.nj;
import defpackage.rd1;
import java.security.GeneralSecurityException;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class PrimitiveRegistry {
    public final HashMap a;
    public final HashMap b;

    public PrimitiveRegistry(Builder builder) {
        this.a = new HashMap(builder.a);
        this.b = new HashMap(builder.b);
    }

    public static Builder builder() {
        return new Builder(0);
    }

    public <KeyT extends Key, PrimitiveT> PrimitiveT getPrimitive(KeyT keyt, Class<PrimitiveT> cls) throws GeneralSecurityException {
        rd1 rd1Var = new rd1(keyt.getClass(), cls);
        HashMap map = this.a;
        if (map.containsKey(rd1Var)) {
            return (PrimitiveT) ((PrimitiveConstructor) map.get(rd1Var)).constructPrimitive(keyt);
        }
        gi0.h(rd1Var, "No PrimitiveConstructor for ", " available, see https://developers.google.com/tink/faq/registration_errors");
        return null;
    }

    public <WrappedPrimitiveT> WrappedPrimitiveT wrap(KeysetHandleInterface keysetHandleInterface, MonitoringAnnotations monitoringAnnotations, Class<WrappedPrimitiveT> cls) throws GeneralSecurityException {
        HashMap map = this.b;
        if (map.containsKey(cls)) {
            PrimitiveWrapper primitiveWrapper = (PrimitiveWrapper) map.get(cls);
            return (WrappedPrimitiveT) primitiveWrapper.wrap(keysetHandleInterface, monitoringAnnotations, new nj(this, primitiveWrapper, (byte) 2));
        }
        my1.i(cls, "No wrapper found for ");
        return null;
    }

    public static Builder builder(PrimitiveRegistry primitiveRegistry) {
        return new Builder(primitiveRegistry);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final HashMap a;
        public final HashMap b;

        public Builder(PrimitiveRegistry primitiveRegistry) {
            this.a = new HashMap(primitiveRegistry.a);
            this.b = new HashMap(primitiveRegistry.b);
        }

        public PrimitiveRegistry build() {
            return new PrimitiveRegistry(this);
        }

        public <KeyT extends Key, PrimitiveT> Builder registerPrimitiveConstructor(PrimitiveConstructor<KeyT, PrimitiveT> primitiveConstructor) throws GeneralSecurityException {
            if (primitiveConstructor == null) {
                cs.h("primitive constructor must be non-null");
                return null;
            }
            rd1 rd1Var = new rd1(primitiveConstructor.getKeyClass(), primitiveConstructor.getPrimitiveClass());
            HashMap map = this.a;
            if (!map.containsKey(rd1Var)) {
                map.put(rd1Var, primitiveConstructor);
                return this;
            }
            PrimitiveConstructor primitiveConstructor2 = (PrimitiveConstructor) map.get(rd1Var);
            if (primitiveConstructor2.equals(primitiveConstructor) && primitiveConstructor.equals(primitiveConstructor2)) {
                return this;
            }
            my1.i(rd1Var, "Attempt to register non-equal PrimitiveConstructor object for already existing object of type: ");
            return null;
        }

        public <InputPrimitiveT, WrapperPrimitiveT> Builder registerPrimitiveWrapper(PrimitiveWrapper<InputPrimitiveT, WrapperPrimitiveT> primitiveWrapper) throws GeneralSecurityException {
            if (primitiveWrapper == null) {
                cs.h("wrapper must be non-null");
                return null;
            }
            Class primitiveClass = primitiveWrapper.getPrimitiveClass();
            HashMap map = this.b;
            if (!map.containsKey(primitiveClass)) {
                map.put(primitiveClass, primitiveWrapper);
                return this;
            }
            PrimitiveWrapper primitiveWrapper2 = (PrimitiveWrapper) map.get(primitiveClass);
            if (primitiveWrapper2.equals(primitiveWrapper) && primitiveWrapper.equals(primitiveWrapper2)) {
                return this;
            }
            my1.i(primitiveClass, "Attempt to register non-equal PrimitiveWrapper object or input class object for already existing object of type");
            return null;
        }

        private Builder() {
            this.a = new HashMap();
            this.b = new HashMap();
        }

        public /* synthetic */ Builder(int i) {
            this();
        }
    }
}
