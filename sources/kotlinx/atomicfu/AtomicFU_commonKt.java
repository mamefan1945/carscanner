package kotlinx.atomicfu;

import defpackage.a;
import defpackage.w82;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class AtomicFU_commonKt {
    public static final <T> AtomicArray<T> atomicArrayOfNulls(int i) {
        return new AtomicArray<>(i);
    }

    public static final boolean getAndUpdate(AtomicBoolean atomicBoolean, Function1<? super Boolean, Boolean> function1) {
        boolean value;
        atomicBoolean.getClass();
        function1.getClass();
        do {
            value = atomicBoolean.getValue();
        } while (!atomicBoolean.compareAndSet(value, function1.invoke(Boolean.valueOf(value)).booleanValue()));
        return value;
    }

    public static final Void loop(AtomicBoolean atomicBoolean, Function1<? super Boolean, w82> function1) {
        atomicBoolean.getClass();
        function1.getClass();
        while (true) {
            function1.invoke(Boolean.valueOf(atomicBoolean.getValue()));
        }
    }

    public static final void update(AtomicBoolean atomicBoolean, Function1<? super Boolean, Boolean> function1) {
        boolean value;
        atomicBoolean.getClass();
        function1.getClass();
        do {
            value = atomicBoolean.getValue();
        } while (!atomicBoolean.compareAndSet(value, function1.invoke(Boolean.valueOf(value)).booleanValue()));
    }

    public static final boolean updateAndGet(AtomicBoolean atomicBoolean, Function1<? super Boolean, Boolean> function1) {
        boolean value;
        boolean zBooleanValue;
        atomicBoolean.getClass();
        function1.getClass();
        do {
            value = atomicBoolean.getValue();
            zBooleanValue = function1.invoke(Boolean.valueOf(value)).booleanValue();
        } while (!atomicBoolean.compareAndSet(value, zBooleanValue));
        return zBooleanValue;
    }

    public static final <T> Void loop(AtomicRef<T> atomicRef, Function1<? super T, w82> function1) {
        atomicRef.getClass();
        function1.getClass();
        while (true) {
            function1.invoke(atomicRef.getValue());
        }
    }

    public static final Void loop(AtomicInt atomicInt, Function1<? super Integer, w82> function1) {
        atomicInt.getClass();
        function1.getClass();
        while (true) {
            function1.invoke(Integer.valueOf(atomicInt.getValue()));
        }
    }

    public static final Void loop(AtomicLong atomicLong, Function1<? super Long, w82> function1) {
        atomicLong.getClass();
        function1.getClass();
        while (true) {
            function1.invoke(Long.valueOf(atomicLong.getValue()));
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r0v0, types: [T, java.lang.Object] */
    public static final <T> T getAndUpdate(AtomicRef<T> atomicRef, Function1<? super T, ? extends T> function1) {
        ?? r0;
        atomicRef.getClass();
        function1.getClass();
        do {
            r0 = (Object) atomicRef.getValue();
        } while (!atomicRef.compareAndSet(r0, function1.invoke(r0)));
        return r0;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static final <T> void update(AtomicRef<T> atomicRef, Function1<? super T, ? extends T> function1) {
        a aVar;
        atomicRef.getClass();
        function1.getClass();
        do {
            aVar = (Object) atomicRef.getValue();
        } while (!atomicRef.compareAndSet(aVar, function1.invoke(aVar)));
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static final <T> T updateAndGet(AtomicRef<T> atomicRef, Function1<? super T, ? extends T> function1) {
        a aVar;
        T tInvoke;
        atomicRef.getClass();
        function1.getClass();
        do {
            aVar = (Object) atomicRef.getValue();
            tInvoke = function1.invoke(aVar);
        } while (!atomicRef.compareAndSet(aVar, tInvoke));
        return tInvoke;
    }

    public static final int getAndUpdate(AtomicInt atomicInt, Function1<? super Integer, Integer> function1) {
        int value;
        atomicInt.getClass();
        function1.getClass();
        do {
            value = atomicInt.getValue();
        } while (!atomicInt.compareAndSet(value, function1.invoke(Integer.valueOf(value)).intValue()));
        return value;
    }

    public static final void update(AtomicInt atomicInt, Function1<? super Integer, Integer> function1) {
        int value;
        atomicInt.getClass();
        function1.getClass();
        do {
            value = atomicInt.getValue();
        } while (!atomicInt.compareAndSet(value, function1.invoke(Integer.valueOf(value)).intValue()));
    }

    public static final int updateAndGet(AtomicInt atomicInt, Function1<? super Integer, Integer> function1) {
        int value;
        int iIntValue;
        atomicInt.getClass();
        function1.getClass();
        do {
            value = atomicInt.getValue();
            iIntValue = function1.invoke(Integer.valueOf(value)).intValue();
        } while (!atomicInt.compareAndSet(value, iIntValue));
        return iIntValue;
    }

    public static final long getAndUpdate(AtomicLong atomicLong, Function1<? super Long, Long> function1) {
        long value;
        atomicLong.getClass();
        function1.getClass();
        do {
            value = atomicLong.getValue();
        } while (!atomicLong.compareAndSet(value, function1.invoke(Long.valueOf(value)).longValue()));
        return value;
    }

    public static final void update(AtomicLong atomicLong, Function1<? super Long, Long> function1) {
        long value;
        atomicLong.getClass();
        function1.getClass();
        do {
            value = atomicLong.getValue();
        } while (!atomicLong.compareAndSet(value, function1.invoke(Long.valueOf(value)).longValue()));
    }

    public static final long updateAndGet(AtomicLong atomicLong, Function1<? super Long, Long> function1) {
        long value;
        long jLongValue;
        atomicLong.getClass();
        function1.getClass();
        do {
            value = atomicLong.getValue();
            jLongValue = function1.invoke(Long.valueOf(value)).longValue();
        } while (!atomicLong.compareAndSet(value, jLongValue));
        return jLongValue;
    }
}
